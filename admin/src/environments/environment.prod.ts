const baseUrl = 'https://api.production.com';

export const environment = {
  production: true,
  application: {
    baseUrl,
    name: 'product-management',
    version: 'v0.0.1',
    encryptionKey: 'm5Bc3+%kEbe23kwj=1a-l]m3x(ak.H{T',
  },
  apis: {
    default: {
      url: 'https://api.production.com',
      rootNamespace: 'product-management',
    },
  },
  storage: {
    host: 'api.production.com',
  },
}
