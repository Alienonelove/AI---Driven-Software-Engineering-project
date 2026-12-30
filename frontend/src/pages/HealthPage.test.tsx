import { cleanup, render, screen } from '@testing-library/react'
import { afterEach, expect, test, vi } from 'vitest'
import { HealthPage } from './HealthPage.tsx'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

function fakeApi(answer: () => Promise<Response>) {
  const fetch = vi.fn(answer)
  vi.stubGlobal('fetch', fetch)
  return fetch
}

function health(status: number, api: string, database: string) {
  const body = { status: database, checks: { api, database } }
  return async () => Response.json(body, { status })
}

test('shows loading while the check is running', () => {
  fakeApi(() => new Promise(() => {}))
  render(<HealthPage />)
  expect(screen.getByRole('status').textContent).toBe('Checking the API...')
})

test('shows healthy when the API answers 200', async () => {
  const fetch = fakeApi(health(200, 'Healthy', 'Healthy'))
  render(<HealthPage />)
  await screen.findByText('The API and database are healthy.')
  expect(fetch).toHaveBeenCalledWith('/health')
})

test('shows a database problem when the API answers 503', async () => {
  fakeApi(health(503, 'Healthy', 'Unhealthy'))
  render(<HealthPage />)
  await screen.findByText('The API is running, but the database has a problem.')
})

test('shows unreachable when the request fails', async () => {
  fakeApi(() => Promise.reject(new TypeError('Failed to fetch')))
  render(<HealthPage />)
  await screen.findByText('The API is unreachable.')
})

test('shows unreachable when the answer is not from the API', async () => {
  // The Vite dev server answers like this when the API is stopped.
  fakeApi(async () => new Response('', { status: 502 }))
  render(<HealthPage />)
  await screen.findByText('The API is unreachable.')
})
