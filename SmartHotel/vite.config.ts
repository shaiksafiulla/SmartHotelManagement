
import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";
import { VitePWA } from "vite-plugin-pwa";
import { defineConfig } from "vite";
import path from "node:path";

export default defineConfig({
  server: {
  host: "0.0.0.0",
  port: 5174,
  strictPort: true,
  proxy: {
    "/api": {
      target: process.env.VITE_API_PROXY_TARGET || "http://localhost:5263",
      changeOrigin: true,
      secure: false,
    },
  },
},
  plugins: [
    react(),
    tailwindcss(),

    
VitePWA({
  registerType: "prompt",

  workbox: {
    globPatterns: [
      "**/*.{js,css,html,ico,png,svg,webmanifest}",
    ],
    navigateFallback: "index.html",
  },

  manifest: {
    name: "SmartHotel Management",
    short_name: "SmartHotel",
    description: "Hotel Management ERP Platform",
    theme_color: "#ffffff",
    background_color: "#ffffff",
    display: "standalone",
    orientation: "any",
    icons: [
      {
        src: "/pwa-192x192.png",
        sizes: "192x192",
        type: "image/png",
      },
      {
        src: "/pwa-512x512.png",
        sizes: "512x512",
        type: "image/png",
      },
    ],
  },
}),

  ],

  resolve: {
    alias: {
      "@": path.resolve(import.meta.dirname, "./src"),
    },
  },
});
