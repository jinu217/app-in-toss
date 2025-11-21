import { defineConfig } from '@apps-in-toss/web-framework/config';

export default defineConfig({
  appName: 'chainsaw-grow-up',
  brand: {
    displayName: ' 전기톱키우기',
    primaryColor: '#55fa9fff',
    icon: "https://permanent-assets.bonobo.kr/%E1%84%8C%E1%85%A5%E1%86%AB%E1%84%80%E1%85%B5%E1%84%90%E1%85%A9%E1%86%B8%E1%84%8F%E1%85%B5%E1%84%8B%E1%85%AE%E1%84%80%E1%85%B5_%E1%84%8B%E1%85%A1%E1%84%8B%E1%85%B5%E1%84%8F%E1%85%A9%E1%86%AB.PNG",
    bridgeColorMode: 'inverted',
  },
  web: {
    host: '100.112.26.14',
    port: 5173,
    commands: {
      dev: 'vite --host',
      build: 'tsc -b && vite build',
    },
  },
  permissions: [],
  outdir: 'dist',

  // ⭐ 이 부분이 문제였음
  webViewProps: {
    type: 'game'   // 'partner' / 'game' / 'external' 중 하나
  }
});
