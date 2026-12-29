export interface ApiResponse {
  status: number
  body: unknown
}

// The one place that calls the backend API. It throws if the API cannot be
// reached or does not answer with JSON.
export async function apiGet(path: string): Promise<ApiResponse> {
  const response = await fetch(path)
  return { status: response.status, body: await response.json() }
}
