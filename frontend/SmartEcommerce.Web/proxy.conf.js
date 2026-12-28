const apiTarget =
  process.env['APISERVICE_HTTPS'] ||
  process.env['services__apiservice__https__0'] ||
  process.env['APISERVICE_HTTP'] ||
  process.env['services__apiservice__http__0'] ||
  'https://localhost:7399';

module.exports = {
  '/api': {
    target: apiTarget,
    secure: false,
    changeOrigin: true,
    pathRewrite: { '^/api': '' },
  },
};
