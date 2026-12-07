namespace EscoSeller.Application.Customers;

/// <summary>What the customer sees and edits in "Minha conta" (CLI-02).</summary>
/// <param name="IsOwner">Shows the shortcut between the customer area and the owner panel (D-64).</param>
/// <param name="IsAwaitingLinkReview">No orders until the owner reviews the pre-registration (RN-22).</param>
public sealed record MyProfile(string FullName, string? Email, string? Phone, bool IsOwner, bool IsAwaitingLinkReview);
