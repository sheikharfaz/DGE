// F04-AC-01.1: styling must go through design tokens.
import { readdirSync, readFileSync } from 'node:fs'
import { join, relative } from 'node:path'
import { fileURLToPath } from 'node:url'

const src = fileURLToPath(new URL('../src', import.meta.url))
const PRIMITIVES = 'styles/tokens/primitives.css'

const rules = [
  { name: 'raw colour value', pattern: /#(?:[0-9a-f]{8}|[0-9a-f]{6}|[0-9a-f]{3,4})\b|\b(?:rgb|rgba|hsl|hsla|oklch)\(/i },
  {
    name: 'default Tailwind palette',
    pattern: /\b(?:bg|text|border|ring|fill|stroke|from|to|via)-(?:slate|gray|zinc|neutral|stone|red|orange|amber|yellow|lime|green|emerald|teal|cyan|sky|blue|indigo|violet|purple|fuchsia|pink|rose)-\d{2,3}\b|\b(?:bg|text|border)-(?:white|black)\b/,
  },
  // shadcn primitives use a few arbitrary values internally; our own code may not.
  { name: 'arbitrary Tailwind value', pattern: /(?<![\w&])(?:p|m|[pm][xytrbl]|w|h|gap|text|bg|border|rounded|top|left|z|grid-cols|aspect|leading)-\[/, skipUi: true },
  { name: 'gradient', pattern: /\bbg-(?:gradient|linear|radial)-|(?:linear|radial)-gradient\(/ },
]

const problems = []
for (const entry of readdirSync(src, { recursive: true, withFileTypes: true })) {
  if (!entry.isFile() || !/\.(tsx?|css)$/.test(entry.name) || entry.name.includes('.test.')) continue
  const path = join(entry.parentPath, entry.name)
  const name = relative(src, path)
  if (name === PRIMITIVES) continue

  readFileSync(path, 'utf8').split('\n').forEach((line, index) => {
    for (const rule of rules) {
      if (rule.skipUi && name.startsWith('components/ui/')) continue
      if (rule.pattern.test(line)) problems.push(`src/${name}:${index + 1}  ${rule.name}: ${line.trim()}`)
    }
  })
}

if (problems.length) {
  console.error(`Design token violations:\n${problems.join('\n')}`)
  process.exit(1)
}
console.log('Design tokens: no violations')
