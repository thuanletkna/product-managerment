const baseUrl = 'https://localhost:7004';

export const environment = {
  production: false,
  application: {
    baseUrl,
    name: 'product-management',
    version: 'v0.0.1',
    encryptionKey: 'm5Bc3+%kEbe23kwj=1a-l]m3x(ak.H{T',
  },
  apis: {
    default: {
      url: 'https://localhost:7004',
      rootNamespace: 'product-management',
    },
  },
  storage: {
    host: 'localhost:7004',
  },
}
