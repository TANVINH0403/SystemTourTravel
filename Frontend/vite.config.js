import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import path from 'path'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  // Determine which app to serve based on VITE_APP env variable
  const app = process.env.VITE_APP || 'customer'

  const resolveAlias = {
    alias: {
      '@': path.resolve(__dirname, './src'),
      '@assets': path.resolve(__dirname, './src/assets'),
      '@components': path.resolve(__dirname, './src/components'),
      '@layouts': path.resolve(__dirname, './src/layouts'),
      '@pages': path.resolve(__dirname, './src/pages'),
      '@features': path.resolve(__dirname, './src/features'),
      '@hooks': path.resolve(__dirname, './src/hooks'),
      '@context': path.resolve(__dirname, './src/context'),
      '@redux': path.resolve(__dirname, './src/redux'),
      '@services': path.resolve(__dirname, './src/services'),
      '@utils': path.resolve(__dirname, './src/utils'),
    }
  };

  if (app === 'admin') {
    return {
      plugins: [
        react(),
        {
          name: 'admin-dev-server',
          configureServer(server) {
            server.middlewares.use((req, res, next) => {
              if (req.url === '/' || req.url === '/index.html') {
                req.url = '/admin.html';
              }
              next();
            });
          }
        }
      ],
      resolve: resolveAlias,
      server: {
        port: 5174,
      },
      build: {
        outDir: 'dist-admin',
        rollupOptions: {
          input: path.resolve(__dirname, 'admin.html'),
        },
      },
    }
  }

  // Default: Customer app
  return {
    plugins: [react()],
    resolve: resolveAlias,
    server: {
      port: 5173,
    },
    build: {
      outDir: 'dist',
      rollupOptions: {
        input: path.resolve(__dirname, 'index.html'),
      },
    },
  }
})
