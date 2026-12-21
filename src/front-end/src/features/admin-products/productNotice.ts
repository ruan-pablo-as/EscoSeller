/** What a product page says after another page sends the owner there. */
const noticeTexts = {
  created: 'Produto criado como rascunho. Ele só aparece para os clientes depois que você publicar.',
  deleted: 'Produto excluído.',
} as const

export type ProductNotice = keyof typeof noticeTexts

/** The navigation state: navigate(ADMIN_PRODUCTS_ROUTE, { state: withProductNotice('deleted') }). */
export function withProductNotice(notice: ProductNotice) {
  return { productNotice: notice }
}

export function readProductNotice(locationState: unknown): string | null {
  const notice = (locationState as { productNotice?: unknown } | null)?.productNotice
  const isKnownNotice = typeof notice === 'string' && Object.hasOwn(noticeTexts, notice)
  return isKnownNotice ? noticeTexts[notice as ProductNotice] : null
}
