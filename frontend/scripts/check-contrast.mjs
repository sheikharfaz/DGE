// F04-AC-01.2: every semantic text/background pair meets WCAG AA.
import { readFileSync } from 'node:fs'

const read = (name) => readFileSync(new URL(`../src/styles/tokens/${name}`, import.meta.url), 'utf8')
const tokens = new Map(
  [...(read('primitives.css') + read('semantic.css')).matchAll(/^\s*(--[\w-]+):\s*([^;]+);/gm)].map((m) => [m[1], m[2].trim()]),
)

function resolve(name) {
  const value = tokens.get(name)
  if (!value) throw new Error(`Unknown token ${name}`)
  const ref = value.match(/^var\((--[\w-]+)\)$/)
  return ref ? resolve(ref[1]) : value
}

function luminance(hex) {
  const [r, g, b] = [1, 3, 5].map((i) => {
    const c = parseInt(hex.slice(i, i + 2), 16) / 255
    return c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4
  })
  return 0.2126 * r + 0.7152 * g + 0.0722 * b
}

function ratio(a, b) {
  const [hi, lo] = [luminance(resolve(a)), luminance(resolve(b))].sort((x, y) => y - x)
  return (hi + 0.05) / (lo + 0.05)
}

// [foreground, background, minimum]. 4.5 for text, 3 for control borders and focus rings.
const pairs = [
  ['--fg', '--bg', 4.5],
  ['--fg', '--surface', 4.5],
  ['--fg', '--warning-tint', 4.5],
  ['--fg-muted', '--bg', 4.5],
  ['--fg-muted', '--surface', 4.5],
  ['--fg-muted', '--tint', 4.5],
  ['--primary', '--bg', 4.5],
  ['--primary', '--tint', 4.5],
  ['--primary-fg', '--primary', 4.5],
  ['--primary-fg', '--primary-hover', 4.5],
  ['--primary-fg-muted', '--primary', 4.5],
  ['--interactive', '--surface', 4.5],
  ['--danger', '--danger-tint', 4.5],
  ['--border-strong', '--surface', 3],
  ['--focus', '--surface', 3],
  ['--highlight', '--primary', 3],
]

let failed = false
for (const [fg, bg, min] of pairs) {
  const value = ratio(fg, bg)
  const ok = value >= min
  failed ||= !ok
  console.log(`${ok ? 'pass' : 'FAIL'}  ${value.toFixed(2).padStart(5)}:1 (min ${min})  ${fg} on ${bg}`)
}
process.exit(failed ? 1 : 0)
