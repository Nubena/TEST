import type { AuthenticatedUser } from '@/models/authenticatedUser'
import type { User } from '@/models/user'
import api from '@/services/api.service'

export async function register(username: string, password: string): Promise<User> {
  const response = await api.post<User>('/users/register', {
    username,
    password
  })

  return response.data
}

export async function login(username: string, password: string): Promise<AuthenticatedUser> {

  const response = await api.post<AuthenticatedUser>('/users/connect', {
    username,
    password
  })

  return response.data
}
