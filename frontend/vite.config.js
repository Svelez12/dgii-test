export default {
  build: {outDir: '../src/Web.Api/wwwroot', emptyOutDir: true},
  server: {
    port: Number(process.env.PORT || 5173),
    strictPort: true,
    proxy: {'/api': process.env.API_URL || 'http://localhost:5000'}
  }
}
