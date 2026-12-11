// @vitest-environment jsdom
import { cleanup, render, screen } from '@testing-library/react'
import { Provider } from 'react-redux'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import { createStore } from '@/app/store'
import { loadAuthState, signedIn, signedOut, STORAGE_KEY } from '@/features/auth/authSlice'
import { ProtectedRoute } from '@/features/auth/ProtectedRoute'
import { favoritesApi } from '@/features/favorites/favoritesApi'
import { NewsCard } from '@/features/news/NewsCard'
import { SourceNotice } from '@/features/news/SourceNotice'

const session = { token: 't', username: 'alice', expiresAt: new Date(Date.now() + 60_000).toISOString() }

beforeEach(() => sessionStorage.clear())
afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

test('F01-AC-03.1 signed-out visitors are sent to the login page', () => {
  render(
    <Provider store={createStore()}>
      <MemoryRouter initialEntries={['/favorites']}>
        <Routes>
          <Route path="/login" element={<p>login page</p>} />
          <Route element={<ProtectedRoute />}>
            <Route path="/favorites" element={<p>secret</p>} />
          </Route>
        </Routes>
      </MemoryRouter>
    </Provider>,
  )

  expect(screen.getByText('login page')).toBeTruthy()
  expect(screen.queryByText('secret')).toBeNull()
})

test('F01-AC-03.2 logout removes the stored token', () => {
  const store = createStore()
  store.dispatch(signedIn(session))
  expect(sessionStorage.getItem(STORAGE_KEY)).toContain('alice')

  store.dispatch(signedOut())

  expect(sessionStorage.getItem(STORAGE_KEY)).toBeNull()
  expect(store.getState().auth.session).toBeNull()
})

test('F01-AC-03.3 a 401 from the API ends the session and says why', async () => {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('{}', { status: 401 })))
  const store = createStore()
  store.dispatch(signedIn(session))

  await store.dispatch(favoritesApi.endpoints.getFavorites.initiate())

  expect(store.getState().auth).toEqual({ session: null, expired: true })
})

test('F01-AC-03.3 a stored token that has expired is discarded on reload', () => {
  sessionStorage.setItem(STORAGE_KEY, JSON.stringify({ ...session, expiresAt: '2000-01-01T00:00:00Z' }))

  expect(loadAuthState()).toEqual({ session: null, expired: true })
})

test('F02-AC-06.1 a card without an image names the publisher and opens in a new tab', () => {
  render(
    <NewsCard
      action={null}
      item={{
        id: 'hn-1',
        title: 'A story',
        summary: null,
        imageUrl: null,
        source: 'Hacker News',
        publishedAt: '2026-12-11T00:00:00Z',
        url: 'https://www.example.com/a',
      }}
    />,
  )

  const link = screen.getByRole('link', { name: 'A story' })
  expect(link.getAttribute('target')).toBe('_blank')
  expect(link.getAttribute('rel')).toBe('noopener noreferrer')
  expect(screen.getByTestId('image-placeholder').textContent).toContain('example.com')
})

test('F02-AC-06.3 a failed source is named in a notice', () => {
  render(<SourceNotice failedSources={['Hacker News']} />)

  expect(screen.getByRole('status').textContent).toContain('Hacker News is unavailable right now')
})
