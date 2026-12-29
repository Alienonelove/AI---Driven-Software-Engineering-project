import { apiGet } from './client.ts'

export type HealthResult = 'healthy' | 'database-problem' | 'unreachable'

export async function getHealth(): Promise<HealthResult> {
  try {
    const { status, body } = await apiGet('/health')
    const health = (body as { status?: string } | null)?.status

    if (status === 200 && health === 'Healthy') return 'healthy'
    if (status === 503 && health === 'Unhealthy') return 'database-problem'
    return 'unreachable'
  } catch {
    return 'unreachable'
  }
}
