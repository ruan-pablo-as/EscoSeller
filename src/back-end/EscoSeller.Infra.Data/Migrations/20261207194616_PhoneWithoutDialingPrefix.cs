using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscoSeller.Infra.Data.Migrations;

/// <summary>
/// The sign-up trigger (SupabaseIntegration) kept a typed "(041) 99999-8888" as "041999998888", without the country
/// code: leading zeros are dialing prefixes, not part of the number. Now the trigger follows the same rule as
/// CustomerPhone in the Domain and lib/phone.ts in the front-end. Only the phone part of the function changes, and
/// "create or replace" keeps the function's owner and privileges (D-61).
/// </summary>
public partial class PhoneWithoutDialingPrefix : Migration
{
    private const string PhoneRuleWithoutDialingPrefix = """
        -- Stored with the country code (wa.me links need it): area code + number = 10 or 11 digits.
        -- Leading zeros are dialing prefixes, as in "(041) 99999-8888" or "0055 41 ...".
        phone_digits := ltrim(regexp_replace(new.raw_user_meta_data ->> 'phone', '\D', '', 'g'), '0');
        if length(phone_digits) in (10, 11) then
            phone_digits := '55' || phone_digits;
        end if;
        if length(phone_digits) not between 12 and 13 or left(phone_digits, 2) <> '55' then
            phone_digits := null;
        end if;
        """;

    private const string PreviousPhoneRule = """
        -- Stored with the country code (wa.me links need it): area code + number = 10 or 11 digits.
        phone_digits := regexp_replace(new.raw_user_meta_data ->> 'phone', '\D', '', 'g');
        if length(phone_digits) in (10, 11) then
            phone_digits := '55' || phone_digits;
        end if;
        if length(phone_digits) not between 12 and 13 then
            phone_digits := null;
        end if;
        """;

    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(CreateCustomerFunctionWith(PhoneRuleWithoutDialingPrefix));

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(CreateCustomerFunctionWith(PreviousPhoneRule));

    // The same function as in SupabaseIntegration (comments there), with the given phone rule.
    private static string CreateCustomerFunctionWith(string phoneRule) => $$"""
        create or replace function private.create_customer_for_auth_user()
        returns trigger
        language plpgsql
        security definer
        set search_path = ''
        as $$
        declare
            max_name_length constant integer := 120;
            customer_name text;
            phone_digits text;
            email_belongs_to_another_customer boolean;
            phone_matches_a_pre_registration boolean;
        begin
            if new.email is null or new.email_confirmed_at is null then
                return new;
            end if;

            if tg_op = 'UPDATE' and old.email_confirmed_at is not null then
                return new;
            end if;

            if exists (select 1 from public.customers where auth_user_id = new.id) then
                return new;
            end if;

            begin
                customer_name := nullif(
                    left(trim(regexp_replace(new.raw_user_meta_data ->> 'full_name', '[[:cntrl:]]', '', 'g')), max_name_length),
                    '');
                customer_name := coalesce(
                    customer_name,
                    nullif(left(split_part(new.email, '@', 1), max_name_length), ''),
                    'Cliente');

        {{phoneRule}}

                phone_matches_a_pre_registration := phone_digits is not null and exists (
                    select 1 from public.customers
                     where auth_user_id is null
                       and anonymized_at is null
                       and phone = phone_digits);

                email_belongs_to_another_customer := exists (
                    select 1 from public.customers where lower(email) = lower(new.email));

                insert into public.customers (auth_user_id, full_name, email, phone, awaiting_link_review)
                values (
                    new.id,
                    customer_name,
                    case when email_belongs_to_another_customer then null else new.email end,
                    phone_digits,
                    phone_matches_a_pre_registration);
            exception
                when others then
                    raise warning 'customer creation failed for auth user % (sqlstate %)', new.id, sqlstate;
            end;

            return new;
        end;
        $$;
        """;
}
