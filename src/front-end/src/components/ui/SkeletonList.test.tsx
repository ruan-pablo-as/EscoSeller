import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { SkeletonList } from './SkeletonList'

describe('SkeletonList', () => {
  it('tells screen readers what is loading', () => {
    render(<SkeletonList label="Carregando produtos…" />)

    expect(screen.getByRole('status')).toHaveTextContent('Carregando produtos…')
  })
})
