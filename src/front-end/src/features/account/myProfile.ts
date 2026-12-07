/** GET/PUT /api/me/profile (CLI-02). */
export interface MyProfile {
  fullName: string
  email: string | null
  phone: string | null
  /** Shows the shortcut to the owner panel (D-64). */
  isOwner: boolean
  /** No orders until the owner reviews the pre-registration (RN-22). */
  isAwaitingLinkReview: boolean
}

export interface UpdateMyProfileRequest {
  fullName: string
  phone: string
}

export const MY_PROFILE_PATH = '/api/me/profile'
