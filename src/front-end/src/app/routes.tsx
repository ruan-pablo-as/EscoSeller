import type { RouteObject } from 'react-router'
import { RequireOwner } from '../features/account'
import { ADMIN_PRODUCTS_ROUTE, NEW_PRODUCT_ROUTE, PRODUCTION_ROUTE } from '../features/admin-products'
import { RedirectIfLoggedIn, RequireAuth } from '../features/auth'
import { AdminLayout, CustomerLayout } from '../features/shell'
import { AccountPage } from '../pages/AccountPage'
import { AdminHomePage } from '../pages/AdminHomePage'
import { AdminNewProductPage } from '../pages/AdminNewProductPage'
import { AdminProductionPage } from '../pages/AdminProductionPage'
import { AdminProductPage } from '../pages/AdminProductPage'
import { AdminProductsPage } from '../pages/AdminProductsPage'
import { ConfirmEmailPage } from '../pages/ConfirmEmailPage'
import { ForgotPasswordPage } from '../pages/ForgotPasswordPage'
import { LandingPage } from '../pages/LandingPage'
import { LoginPage } from '../pages/LoginPage'
import { NotFoundPage } from '../pages/NotFoundPage'
import { ResetPasswordPage } from '../pages/ResetPasswordPage'
import { ShopPage } from '../pages/ShopPage'
import { SignUpPage } from '../pages/SignUpPage'
import { RootLayout } from './RootLayout'

/** Paths in English (docs/12); the e-mail templates point to /auth/confirm and /auth/reset-password (docs/08). */
export const routes: RouteObject[] = [
  {
    element: <RootLayout />,
    children: [
      {
        element: <RedirectIfLoggedIn />,
        children: [
          { path: '/', element: <LandingPage /> },
          { path: '/login', element: <LoginPage /> },
          { path: '/sign-up', element: <SignUpPage /> },
          { path: '/forgot-password', element: <ForgotPasswordPage /> },
        ],
      },
      { path: '/auth/confirm', element: <ConfirmEmailPage /> },
      { path: '/auth/reset-password', element: <ResetPasswordPage /> },
      {
        element: <RequireAuth />,
        children: [
          {
            element: <CustomerLayout />,
            children: [
              { path: '/shop', element: <ShopPage /> },
              { path: '/account', element: <AccountPage /> },
            ],
          },
          {
            element: <RequireOwner />,
            children: [
              {
                element: <AdminLayout />,
                children: [
                  { path: '/admin', element: <AdminHomePage /> },
                  { path: ADMIN_PRODUCTS_ROUTE, element: <AdminProductsPage /> },
                  // The fixed paths win over :productId, so "new" and "production" are never read as an id.
                  { path: NEW_PRODUCT_ROUTE, element: <AdminNewProductPage /> },
                  { path: PRODUCTION_ROUTE, element: <AdminProductionPage /> },
                  { path: `${ADMIN_PRODUCTS_ROUTE}/:productId`, element: <AdminProductPage /> },
                ],
              },
            ],
          },
        ],
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]
