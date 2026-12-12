import { useQuery } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { useAuth } from '../auth'
import { MY_PROFILE_PATH, type MyProfile } from './myProfile'

/** The query key carries the user id, so another login on the same browser never sees this profile. */
export function myProfileQueryKey(userId: string | undefined) {
  return ['my-profile', userId] as const
}

export function useMyProfile() {
  const { session } = useAuth()

  return useQuery({
    queryKey: myProfileQueryKey(session?.user.id),
    queryFn: () => callApi<MyProfile>(MY_PROFILE_PATH),
    enabled: session !== null,
  })
}
