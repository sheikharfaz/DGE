import { useState, type FormEvent } from 'react'
import { Navigate } from 'react-router-dom'
import { useAppDispatch, useAppSelector } from '@/app/hooks'
import { Wordmark } from '@/components/Wordmark'
import { Alert, AlertDescription } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { useLoginMutation } from './authApi'
import { signedIn } from './authSlice'

export function LoginPage() {
  const dispatch = useAppDispatch()
  const { session, expired } = useAppSelector((s) => s.auth)
  const [login, { isLoading, error }] = useLoginMutation()
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [missing, setMissing] = useState(false)

  if (session) return <Navigate to="/" replace />

  async function submit(event: FormEvent) {
    event.preventDefault()
    const incomplete = !username.trim() || !password
    setMissing(incomplete)
    if (incomplete) return
    const result = await login({ username, password })
    if (result.data) dispatch(signedIn(result.data))
  }

  const errorMessage = missing
    ? 'Enter your username and password.'
    : !error
    ? null
    : 'status' in error && error.status === 401
      ? 'Invalid username or password'
      : 'Sign-in is not available right now. Check your connection and try again.'

  return (
    <main className="grid min-h-dvh grid-rows-[auto_1fr] lg:grid-cols-2 lg:grid-rows-1">
      <section className="flex flex-col justify-between gap-8 bg-primary px-6 py-8 text-primary-fg sm:px-12 lg:py-12">
        <Wordmark />
        <div className="max-w-md">
          <h1 className="text-3xl leading-tight font-semibold sm:text-4xl lg:text-5xl">
            Space and technology news in one list
          </h1>
          <p className="mt-4 text-lg text-primary-fg-muted">
            Spaceflight News and Hacker News, newest first, with duplicates removed.
          </p>
        </div>
        <div aria-hidden className="hidden h-1.5 w-24 bg-highlight lg:block" />
      </section>

      <section className="flex items-start justify-center bg-surface px-6 py-10 sm:px-12 lg:items-center">
        <form onSubmit={submit} className="flex w-full max-w-sm flex-col gap-5" noValidate>
          <h2 className="text-2xl font-semibold">Sign in</h2>

          {expired && !errorMessage && (
            <Alert className="border-warning bg-warning-tint">
              <AlertDescription className="text-fg">Your session has expired. Please sign in again.</AlertDescription>
            </Alert>
          )}
          {errorMessage && (
            <Alert variant="destructive" className="border-danger bg-danger-tint">
              <AlertDescription className="text-danger">{errorMessage}</AlertDescription>
            </Alert>
          )}

          <div className="flex flex-col gap-2">
            <Label htmlFor="username">Username</Label>
            <Input
              id="username"
              className="h-11"
              autoComplete="username"
              autoCapitalize="none"
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              required
            />
          </div>
          <div className="flex flex-col gap-2">
            <Label htmlFor="password">Password</Label>
            <Input
              id="password"
              className="h-11"
              type="password"
              autoComplete="current-password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />
          </div>
          <Button type="submit" size="lg" className="h-11" disabled={isLoading}>
            {isLoading ? 'Signing in…' : 'Sign in'}
          </Button>
        </form>
      </section>
    </main>
  )
}
