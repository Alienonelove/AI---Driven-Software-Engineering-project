import { useEffect, useState } from 'react'
import { getHealth, type HealthResult } from '../api/health.ts'

const messages: Record<HealthResult | 'loading', string> = {
  loading: 'Checking the API...',
  healthy: 'The API and database are healthy.',
  'database-problem': 'The API is running, but the database has a problem.',
  unreachable: 'The API is unreachable.',
}

export function HealthPage() {
  const [health, setHealth] = useState<HealthResult | 'loading'>('loading')

  useEffect(() => {
    getHealth().then(setHealth)
  }, [])

  return (
    <main>
      <h1>HelpHub</h1>
      <p role="status">{messages[health]}</p>
    </main>
  )
}
