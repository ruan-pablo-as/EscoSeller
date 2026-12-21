import { useLocation } from 'react-router'
import { Alert } from '../../components/ui'
import { readProductNotice } from './productNotice'

/** Confirms what the previous page did, such as "Produto excluído." on the list after a deletion. */
export function ProductNoticeAlert() {
  const location = useLocation()
  const notice = readProductNotice(location.state)

  return notice ? <Alert tone="success">{notice}</Alert> : null
}
