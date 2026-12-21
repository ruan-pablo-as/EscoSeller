import { MAX_IMAGE_BYTES } from './adminProducts'

export interface ChosenPhotos {
  toSend: File[]
  leftOutMessages: string[]
}

export function choosePhotosToSend(chosen: File[], freeSlots: number): ChosenPhotos {
  const tooBig = chosen.filter((photo) => photo.size > MAX_IMAGE_BYTES)
  const toSend = chosen.filter((photo) => photo.size <= MAX_IMAGE_BYTES).slice(0, freeSlots)
  const withoutRoom = chosen.length - tooBig.length - toSend.length

  const leftOutMessages = tooBig.map((photo) => `"${photo.name}" passa de 5 MB e ficou de fora.`)
  if (withoutRoom > 0) {
    leftOutMessages.push(describeWithoutRoom(freeSlots, withoutRoom))
  }
  return { toSend, leftOutMessages }
}

export function describeSent(count: number): string {
  if (count === 0) {
    return ''
  }
  return count === 1 ? '1 foto enviada.' : `${count} fotos enviadas.`
}

function describeWithoutRoom(freeSlots: number, withoutRoom: number): string {
  const room = freeSlots === 1 ? 'Só cabia mais 1 foto' : `Só cabiam mais ${freeSlots} fotos`
  const left = withoutRoom === 1 ? '1 ficou de fora' : `${withoutRoom} ficaram de fora`
  return `${room}: ${left}.`
}
