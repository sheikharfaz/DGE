import { LogOut } from 'lucide-react'
import { NavLink, Outlet } from 'react-router-dom'
import { useAppDispatch, useAppSelector } from '@/app/hooks'
import { signedOut } from '@/features/auth/authSlice'
import { cn } from '@/lib/utils'
import { Wordmark } from './Wordmark'

const links = [
  { to: '/', label: 'News' },
  { to: '/favorites', label: 'My favourites' },
]

export function AppShell() {
  const dispatch = useAppDispatch()
  const username = useAppSelector((s) => s.auth.session?.username)

  return (
    <div className="flex min-h-dvh flex-col">
      <a href="#content" className="sr-only focus:not-sr-only focus:bg-surface focus:p-3">
        Skip to content
      </a>
      <header className="sticky top-0 z-20 bg-primary text-primary-fg">
        {/* Phones: brand and log out on one row, navigation underneath. */}
        <div className="mx-auto flex max-w-page flex-wrap items-center gap-x-8 px-4 sm:h-header sm:flex-nowrap sm:px-6">
          <div className="flex h-14 items-center">
            <Wordmark />
          </div>

          <nav aria-label="Main" className="order-last flex h-11 w-full gap-6 sm:order-none sm:h-full sm:w-auto">
            {links.map((link) => (
              <NavLink
                key={link.to}
                to={link.to}
                end
                className={({ isActive }) =>
                  cn(
                    'flex items-center border-b-4 border-t-4 border-t-transparent font-medium',
                    isActive ? 'border-b-highlight text-primary-fg' : 'border-b-transparent text-primary-fg-muted hover:text-primary-fg',
                  )
                }
              >
                {link.label}
              </NavLink>
            ))}
          </nav>

          <div className="ml-auto flex items-center gap-4">
            <span className="text-sm text-primary-fg-muted">
              <span className="sr-only">Signed in as </span>
              {username}
            </span>
            <button
              type="button"
              onClick={() => dispatch(signedOut())}
              className="flex h-9 items-center gap-2 rounded-md border border-primary-fg-muted px-3 text-sm font-medium hover:bg-primary-hover"
            >
              <LogOut aria-hidden className="size-4" />
              Log out
            </button>
          </div>
        </div>
      </header>

      <main id="content" className="mx-auto w-full max-w-page flex-1 px-4 py-6 sm:px-6 sm:py-8">
        <Outlet />
      </main>
    </div>
  )
}
