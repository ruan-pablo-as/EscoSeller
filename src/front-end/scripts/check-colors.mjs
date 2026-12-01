// Fails the build when a color skips the semantic tokens (D-30, docs/06).
// Raw colors and brand primitives (--brand-*) may only exist in src/styles/tokens.css.
import { readdirSync, readFileSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath } from 'node:url'

const FRONT_END_DIR = fileURLToPath(new URL('..', import.meta.url))
const CHECKED_DIRECTORIES = ['src', '.storybook']
const TOKENS_FILE = join('src', 'styles', 'tokens.css')
const CHECKED_EXTENSIONS = ['.ts', '.tsx', '.css', '.mdx']

const FORBIDDEN_PATTERNS = [
  { description: 'hex color', regex: /#(?:[0-9a-f]{3,4}|[0-9a-f]{6}|[0-9a-f]{8})\b/gi },
  { description: 'color function', regex: /\b(?:rgba?|hsla?|oklch|oklab|lab|lch)\(/gi },
  { description: 'brand primitive (use a semantic token instead)', regex: /--brand-[\w-]+/g },
]

function listFilesToCheck() {
  return CHECKED_DIRECTORIES.flatMap((directory) =>
    readdirSync(join(FRONT_END_DIR, directory), { recursive: true }).map((path) => join(directory, path)),
  )
    .filter((path) => CHECKED_EXTENSIONS.some((extension) => path.endsWith(extension)))
    .filter((path) => path !== TOKENS_FILE)
}

function findProblemsInLine(line) {
  return FORBIDDEN_PATTERNS.flatMap(({ description, regex }) =>
    [...line.matchAll(regex)].map((match) => `${description}: "${match[0]}"`),
  )
}

function findProblemsInFile(path) {
  const lines = readFileSync(join(FRONT_END_DIR, path), 'utf8').split('\n')
  return lines.flatMap((line, index) => findProblemsInLine(line).map((problem) => `${path}:${index + 1}  ${problem}`))
}

const problems = listFilesToCheck().flatMap(findProblemsInFile)

if (problems.length > 0) {
  console.error('Colors outside the design tokens. Use the semantic tokens from src/styles/tokens.css (bg-primary, text-danger...):\n')
  console.error(problems.join('\n'))
  process.exit(1)
}

console.log('check-colors: ok (colors only through semantic tokens)')
