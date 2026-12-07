using EscoSeller.Domain.Customers;
using FluentValidation;

namespace EscoSeller.Application.Customers;

/// <summary>The customer changes their own name and phone (CLI-02). The password is changed in Supabase Auth.</summary>
public sealed class UpdateMyProfile(
    ICustomerRepository customers,
    IValidator<UpdateMyProfileRequest> validator,
    GetMyProfile getMyProfile,
    TimeProvider clock)
{
    /// <returns>Null when the login has no customer.</returns>
    /// <exception cref="ValidationException">The name or the phone is invalid.</exception>
    public async Task<MyProfile?> ExecuteAsync(Guid authUserId, UpdateMyProfileRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var customer = await customers.FindByAuthUserIdAsync(authUserId, cancellationToken);
        if (customer is null)
        {
            return null;
        }

        var previousPhone = customer.Phone;
        customer.UpdateProfile(request.FullName ?? string.Empty, request.Phone ?? string.Empty, clock.GetUtcNow());
        await AskForReviewIfThePhoneIsOfAPreRegistrationAsync(customer, previousPhone, cancellationToken);
        await customers.SaveChangesAsync(cancellationToken);

        return await getMyProfile.ExecuteAsync(authUserId, cancellationToken);
    }

    // RN-22: the typed phone is not verified, so taking the phone of a customer registered by the owner waits for the
    // owner's review, the same as a sign-up with that phone (docs/04). Otherwise anyone could pose as that customer.
    private async Task AskForReviewIfThePhoneIsOfAPreRegistrationAsync(Customer customer, string? previousPhone, CancellationToken cancellationToken)
    {
        if (customer.Phone is null || customer.Phone == previousPhone)
        {
            return;
        }

        if (await customers.IsPhoneOfAPreRegistrationAsync(customer.Phone, cancellationToken))
        {
            customer.WaitForLinkReview();
        }
    }
}
