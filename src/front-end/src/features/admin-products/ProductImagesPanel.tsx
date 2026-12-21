import { useState } from 'react'
import { FileTrigger } from 'react-aria-components'
import { Alert, Badge, Button, ConfirmDialog } from '../../components/ui'
import { describeSaveError, isOutOfDate } from '../../lib/apiErrors'
import { ACCEPTED_IMAGE_TYPES, MAX_PRODUCT_IMAGES, type ProductDetails, type ProductImage } from './adminProducts'
import { choosePhotosToSend, describeSent } from './choosePhotosToSend'
import { OutOfDateAlert } from './OutOfDateAlert'
import { useProductImages } from './useProductImages'

type Feedback =
  | { kind: 'done' | 'warning' | 'error'; message: string }
  | { kind: 'out-of-date'; message: string }

interface Progress {
  sent: number
  total: number
}

export interface ProductImagesPanelProps {
  product: ProductDetails
  onReload: () => Promise<ProductDetails | undefined>
}

function countPhotos(count: number): string {
  return count === 1 ? '1 foto' : `${count} fotos`
}

export function ProductImagesPanel({ product, onReload }: ProductImagesPanelProps) {
  const images = useProductImages(product.id)
  const [feedback, setFeedback] = useState<Feedback | null>(null)
  const [progress, setProgress] = useState<Progress | null>(null)
  const [imageToDelete, setImageToDelete] = useState<ProductImage | null>(null)
  const freeSlots = MAX_PRODUCT_IMAGES - product.images.length
  const isBusy = images.isBusy || progress !== null

  function showFailure(error: unknown, photosSentBefore = 0) {
    if (isOutOfDate(error)) {
      setFeedback({ kind: 'out-of-date', message: error.message })
      return
    }
    const message = [describeSent(photosSentBefore), describeSaveError(error)].filter(Boolean).join(' ')
    setFeedback({ kind: 'error', message })
  }

  async function sendPhotos(chosenFiles: FileList | null) {
    if (!chosenFiles) {
      return
    }
    setFeedback(null)
    const { toSend, leftOutMessages } = choosePhotosToSend(Array.from(chosenFiles), freeSlots)
    let sent = 0
    try {
      for (const photo of toSend) {
        setProgress({ sent, total: toSend.length })
        await images.add.mutateAsync(photo)
        sent += 1
      }
      setFeedback({
        kind: leftOutMessages.length > 0 ? 'warning' : 'done',
        message: [describeSent(sent), ...leftOutMessages].filter(Boolean).join(' '),
      })
    } catch (error) {
      showFailure(error, sent)
    } finally {
      setProgress(null)
    }
  }

  async function moveTo(image: ProductImage, newPosition: number, doneMessage: string) {
    setFeedback(null)
    const imageIds = product.images.map((current) => current.id).filter((id) => id !== image.id)
    imageIds.splice(newPosition, 0, image.id)
    try {
      await images.reorder.mutateAsync({ imageIds })
      setFeedback({ kind: 'done', message: doneMessage })
    } catch (error) {
      showFailure(error)
    }
  }

  async function deleteImage(image: ProductImage) {
    setFeedback(null)
    try {
      await images.remove.mutateAsync(image.id)
      setFeedback({ kind: 'done', message: 'Foto excluída.' })
    } catch (error) {
      showFailure(error)
    } finally {
      setImageToDelete(null)
    }
  }

  async function reloadNewestVersion() {
    const newest = await onReload()
    if (newest) {
      setFeedback(null)
    }
    return newest !== undefined
  }

  return (
    <div className="flex flex-col gap-4">
      <p className="m-0">
        A primeira foto é a capa na vitrine. Envie até {MAX_PRODUCT_IMAGES} fotos em JPG, PNG ou WebP, de até 5 MB cada.
      </p>
      {feedback?.kind === 'done' && <Alert tone="success">{feedback.message}</Alert>}
      {feedback?.kind === 'warning' && <Alert tone="warning">{feedback.message}</Alert>}
      {feedback?.kind === 'error' && <Alert tone="danger">{feedback.message}</Alert>}
      {feedback?.kind === 'out-of-date' && <OutOfDateAlert message={feedback.message} onReload={reloadNewestVersion} />}

      {product.images.length === 0 ? (
        <p className="m-0 text-text-muted">Nenhuma foto ainda. O produto só aparece na vitrine com ao menos uma.</p>
      ) : (
        <ol className="m-0 grid list-none grid-cols-2 gap-4 p-0 sm:grid-cols-3">
          {product.images.map((image, index) => (
            <ImageCard
              key={image.id}
              image={image}
              position={index + 1}
              productName={product.name}
              isLast={index === product.images.length - 1}
              isDisabled={isBusy}
              onMakeCover={() => moveTo(image, 0, `A foto ${index + 1} agora é a capa.`)}
              onMoveBack={() => moveTo(image, index - 1, 'Ordem das fotos salva.')}
              onMoveForward={() => moveTo(image, index + 1, 'Ordem das fotos salva.')}
              onDelete={() => setImageToDelete(image)}
            />
          ))}
        </ol>
      )}

      <div className="flex flex-wrap items-center gap-3">
        <FileTrigger acceptedFileTypes={ACCEPTED_IMAGE_TYPES} allowsMultiple onSelect={sendPhotos}>
          <Button variant="secondary" isDisabled={freeSlots === 0 || isBusy} isPending={progress !== null}>
            Enviar fotos
          </Button>
        </FileTrigger>
        <span className="text-sm text-text-muted" role="status">
          {progress
            ? `Enviando foto ${progress.sent + 1} de ${progress.total}…`
            : `${countPhotos(product.images.length)} de ${MAX_PRODUCT_IMAGES}`}
        </span>
      </div>

      {imageToDelete && (
        <ConfirmDialog
          isOpen
          tone="danger"
          title={`Excluir a foto ${product.images.findIndex((image) => image.id === imageToDelete.id) + 1}?`}
          confirmLabel="Excluir foto"
          cancelLabel="Voltar"
          isPending={images.remove.isPending}
          onConfirm={() => deleteImage(imageToDelete)}
          onCancel={() => setImageToDelete(null)}
        >
          <p className="m-0">Ela sai do produto agora e do site em até um dia. Não dá para desfazer.</p>
        </ConfirmDialog>
      )}
    </div>
  )
}

interface ImageCardProps {
  image: ProductImage
  position: number
  productName: string
  isLast: boolean
  isDisabled: boolean
  onMakeCover: () => void
  onMoveBack: () => void
  onMoveForward: () => void
  onDelete: () => void
}

function ImageCard({ image, position, productName, isLast, isDisabled, ...actions }: ImageCardProps) {
  const isCover = position === 1

  return (
    <li className="flex flex-col gap-2">
      <div className="relative">
        <img
          src={image.url}
          alt={`${productName}, foto ${position}`}
          className="aspect-square w-full rounded-md border border-border object-cover"
        />
        {isCover && (
          <Badge tone="success" className="absolute top-2 left-2">
            Capa
          </Badge>
        )}
      </div>
      <div className="flex flex-wrap gap-2">
        {!isCover && (
          <ImageAction label={`Usar a foto ${position} como capa`} isDisabled={isDisabled} onPress={actions.onMakeCover}>
            Usar como capa
          </ImageAction>
        )}
        {!isCover && (
          <ImageAction label={`Mover a foto ${position} para antes`} isDisabled={isDisabled} onPress={actions.onMoveBack}>
            Antes
          </ImageAction>
        )}
        {!isLast && (
          <ImageAction label={`Mover a foto ${position} para depois`} isDisabled={isDisabled} onPress={actions.onMoveForward}>
            Depois
          </ImageAction>
        )}
        <ImageAction label={`Excluir a foto ${position}`} isDisabled={isDisabled} onPress={actions.onDelete}>
          Excluir
        </ImageAction>
      </div>
    </li>
  )
}

interface ImageActionProps {
  label: string
  isDisabled: boolean
  onPress: () => void
  children: string
}

function ImageAction({ label, isDisabled, onPress, children }: ImageActionProps) {
  return (
    <Button size="sm" variant="secondary" aria-label={label} isDisabled={isDisabled} onPress={onPress}>
      {children}
    </Button>
  )
}
