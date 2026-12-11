// F05-T03: walks the real app at three widths, saves screenshots and checks layout.
// Needs the API on :5080 and `npm run dev` on :5173.
import { mkdirSync, rmSync } from 'node:fs'
import { fileURLToPath } from 'node:url'
import { chromium } from 'playwright'

const BASE = process.env.BASE_URL ?? 'http://localhost:5173'
const OUT = fileURLToPath(new URL('../../docs/screenshots/', import.meta.url))
const viewports = [
  { name: 'mobile', width: 375, height: 812 },
  { name: 'tablet', width: 768, height: 1024 },
  { name: 'desktop', width: 1280, height: 800 },
]

rmSync(OUT, { recursive: true, force: true })
mkdirSync(OUT, { recursive: true })

const problems = []
const check = (ok, message) => {
  if (!ok) problems.push(message)
}

const browser = await chromium.launch()

for (const vp of viewports) {
  const context = await browser.newContext({ viewport: { width: vp.width, height: vp.height } })
  const page = await context.newPage()
  let expectingErrors = false

  page.on('pageerror', (e) => problems.push(`${vp.name}: page error ${e.message}`))
  page.on('console', (m) => {
    // Broken publisher images and deliberately triggered 401/503 responses are expected.
    if (m.type() === 'error' && !expectingErrors && !m.text().startsWith('Failed to load resource')) {
      problems.push(`${vp.name}: console ${m.text()}`)
    }
  })
  page.on('request', (r) => {
    if (['fetch', 'xhr'].includes(r.resourceType()) && !r.url().startsWith(BASE)) {
      problems.push(`${vp.name}: data request left our API: ${r.url()}`)
    }
  })

  async function shot(label, { fullPage = false } = {}) {
    if (fullPage) {
      // Scroll through so lazy images load before the capture.
      for (let y = 0; y < (await page.evaluate(() => document.body.scrollHeight)); y += vp.height) {
        await page.evaluate((top) => window.scrollTo(0, top), y)
        await page.waitForTimeout(150)
      }
      await page.evaluate(() => window.scrollTo(0, 0))
    }
    await page
      .waitForFunction(() => [...document.images].every((i) => i.complete), null, { timeout: 10_000 })
      .catch(() => {})
    await page.evaluate(() => document.fonts.ready)
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth - window.innerWidth)
    check(overflow <= 0, `${vp.name}/${label}: horizontal overflow of ${overflow}px`)
    await page.screenshot({ path: `${OUT}${vp.name}-${label}.jpg`, type: 'jpeg', quality: 80, fullPage })
  }

  async function login(user) {
    await page.getByLabel('Username').fill(user)
    await page.getByLabel('Password').fill(`${user}123`)
    await page.getByRole('button', { name: 'Sign in' }).click()
    await page.getByRole('button', { name: 'Log out' }).waitFor()
  }

  const articles = () => page.locator('article')

  // Signed out
  await page.goto(`${BASE}/favorites`)
  await page.waitForURL('**/login')
  await shot('01-login')

  await page.getByLabel('Username').fill('alice')
  await page.getByLabel('Password').fill('wrong')
  await page.getByRole('button', { name: 'Sign in' }).click()
  await page.getByText('Invalid username or password').waitFor()
  await shot('02-login-error')

  // News
  await login('alice')
  await articles().first().waitFor({ timeout: 20_000 })
  // Start from a clean slate so the run is repeatable.
  await page.evaluate(async () => {
    const { token } = JSON.parse(sessionStorage.getItem('dge-news.session'))
    const headers = { Authorization: `Bearer ${token}` }
    const saved = await (await fetch('/api/favorites', { headers })).json()
    for (const f of saved) await fetch(`/api/favorites/${f.id}`, { method: 'DELETE', headers })
  })
  await page.reload()
  await articles().first().waitFor({ timeout: 20_000 })
  await shot('03-news')
  await shot('04-news-full', { fullPage: true })

  // Empty favourites
  await page.getByRole('link', { name: 'My favourites' }).click()
  await page.getByText('You have no favourites yet').waitFor()
  await shot('05-favourites-empty')

  // Save two
  await page.getByRole('link', { name: 'News', exact: true }).click()
  for (const i of [0, 1]) {
    await articles().nth(i).getByRole('button', { name: /^Save:/ }).click()
    await articles().nth(i).getByRole('button', { name: /^Saved:/ }).waitFor()
  }
  await shot('06-news-saved')
  await page.getByRole('link', { name: 'My favourites' }).click()
  await page.getByRole('heading', { name: 'My favourites' }).waitFor()
  await page.getByRole('button', { name: /^Remove:/ }).nth(1).waitFor()
  check((await articles().count()) === 2, `${vp.name}: expected 2 favourites`)
  await shot('07-favourites', { fullPage: true })

  // Bob must not see alice's favourites
  await page.getByRole('button', { name: 'Log out' }).click()
  await page.waitForURL('**/login')
  await login('bob')
  await page.getByRole('link', { name: 'My favourites' }).click()
  await page.getByText('You have no favourites yet').waitFor()
  await page.getByRole('link', { name: 'News', exact: true }).click()

  // Paging
  await articles().first().waitFor({ timeout: 20_000 })
  check(await page.getByRole('button', { name: 'Previous' }).isDisabled(), `${vp.name}: Previous enabled on page 1`)
  const firstTitle = await articles().first().locator('h2').innerText()
  await page.getByRole('button', { name: 'Next' }).click()
  await page.waitForURL('**page=2**')
  await page.getByText('Page 2').waitFor()
  await articles().first().waitFor({ timeout: 20_000 })
  check((await articles().first().locator('h2').innerText()) !== firstTitle, `${vp.name}: page 2 repeats page 1`)
  await shot('08-page-2')

  // Source filter (Hacker News has no images: shows placeholders)
  await page.getByRole('button', { name: 'Hacker News' }).click()
  await page.waitForURL('**source=hackernews**')
  await page.waitForFunction(
    () => {
      const cards = [...document.querySelectorAll('article')]
      return cards.length > 0 && cards.every((c) => c.innerText.includes('Hacker News'))
    },
    null,
    { timeout: 20_000 },
  )
  await shot('09-filter-hackernews')

  // No results
  await page.getByRole('button', { name: 'All sources' }).click()
  await page.getByRole('searchbox').fill('zzqxjvkwpqzz')
  await page.getByRole('button', { name: 'Search', exact: true }).click()
  await page.getByRole('heading', { name: 'No results' }).waitFor({ timeout: 20_000 })
  await shot('10-no-results')

  // Loading, partial failure and total failure are simulated at the network edge.
  let release
  const gate = new Promise((resolve) => (release = resolve))
  await page.route('**/api/news**', async (route) => {
    await gate
    await route.continue()
  })
  await page.getByRole('searchbox').fill('mars')
  await page.getByRole('button', { name: 'Search', exact: true }).click()
  await page.getByRole('status', { name: 'Loading' }).waitFor()
  await shot('11-loading')
  release()
  await articles().first().waitFor({ timeout: 20_000 })
  await page.unroute('**/api/news**')

  await page.route('**/api/news**', async (route) => {
    const response = await route.fetch()
    const body = await response.json()
    const items = body.items.filter((i) => i.source !== 'Hacker News')
    await route.fulfill({ response, json: { ...body, items, failedSources: ['Hacker News'] } })
  })
  await page.getByRole('searchbox').fill('artemis')
  await page.getByRole('button', { name: 'Search', exact: true }).click()
  await page.getByText('Hacker News is unavailable right now').waitFor({ timeout: 20_000 })
  await shot('12-source-down')
  await page.unroute('**/api/news**')

  expectingErrors = true
  await page.route('**/api/news**', (route) => route.fulfill({ status: 503, json: {} }))
  await page.getByRole('searchbox').fill('venus')
  await page.getByRole('button', { name: 'Search', exact: true }).click()
  await page.getByRole('button', { name: 'Retry' }).waitFor()
  await shot('13-error')
  await page.unroute('**/api/news**')

  // Session expiry: any 401 sends the user back with a message.
  await page.route('**/api/news**', (route) => route.fulfill({ status: 401, json: {} }))
  await page.getByRole('button', { name: 'Retry' }).click()
  await page.getByText('Your session has expired. Please sign in again.').waitFor()
  await shot('14-session-expired')

  await context.close()
  console.log(`${vp.name}: done`)
}

await browser.close()

if (problems.length) {
  console.error(`\n${problems.length} problem(s):\n${problems.join('\n')}`)
  process.exit(1)
}
console.log('\nAll layout and behaviour checks passed')
