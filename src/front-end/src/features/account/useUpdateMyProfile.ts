import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { useAuth } from '../auth'
import { MY_PROFILE_PATH, type MyProfile, type UpdateMyProfileRequest } from './myProfile'
import { myProfileQueryKey } from './useMyProfile'

export function useUpdateMyProfile() {
  const { session } = useAuth()
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: UpdateMyProfileRequest) => callApi<MyProfile>(MY_PROFILE_PATH, { method: 'PUT', body: request }),
    onSuccess: (savedProfile) => queryClient.setQueryData(myProfileQueryKey(session?.user.id), savedProfile),
  })
}
