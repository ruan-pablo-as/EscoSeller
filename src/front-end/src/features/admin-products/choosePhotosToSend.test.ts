import { describe, expect, it } from 'vitest'
import { MAX_IMAGE_BYTES } from './adminProducts'
import { choosePhotosToSend, describeSent } from './choosePhotosToSend'

function photo(name: string, size = 1000): File {
  const file = new File(['x'], name, { type: 'image/jpeg' })
  Object.defineProperty(file, 'size', { value: size })
  return file
}

describe('choosePhotosToSend', () => {
  it('sends every photo when they fit', () => {
    const chosen = [photo('a.jpg'), photo('b.jpg')]

    expect(choosePhotosToSend(chosen, 6)).toEqual({ toSend: chosen, leftOutMessages: [] })
  })

  it('leaves out the photos over 5 MB, by name', () => {
    const small = photo('pequena.jpg')

    const result = choosePhotosToSend([photo('enorme.jpg', MAX_IMAGE_BYTES + 1), small], 6)

    expect(result).toEqual({ toSend: [small], leftOutMessages: ['"enorme.jpg" passa de 5 MB e ficou de fora.'] })
  })

  it('sends only what fits in the free slots, in the order chosen', () => {
    const [first, second, third] = [photo('a.jpg'), photo('b.jpg'), photo('c.jpg')]

    const result = choosePhotosToSend([first, second, third], 2)

    expect(result).toEqual({ toSend: [first, second], leftOutMessages: ['Só cabiam mais 2 fotos: 1 ficou de fora.'] })
  })
})

describe('describeSent', () => {
  it.each([
    [0, ''],
    [1, '1 foto enviada.'],
    [3, '3 fotos enviadas.'],
  ])('describes %i photos sent', (count, message) => {
    expect(describeSent(count)).toBe(message)
  })
})
