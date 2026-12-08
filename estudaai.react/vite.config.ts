import { defineConfig, loadEnv } from 'vite';
import plugin from '@vitejs/plugin-react';

export default defineConfig(({ mode }) => {
    const env = loadEnv(mode, process.cwd(), '');

    return {
        plugins: [plugin()],
        server: {
            port: 57034,
            strictPort: true,
            proxy: {
                '/api': {
                    target: env.API_PROXY_TARGET || 'http://localhost:5088',
                    changeOrigin: true,
                    rewrite: (path) => path.replace(/^\/api(?=\/|$)/, ''),
                },
            },
        },
    };
});
