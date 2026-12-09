import type { CapacitorConfig } from '@capacitor/cli';

const config: CapacitorConfig = {
  appId: 'app.kairo.organizacao',
  appName: 'Kairo',
  webDir: 'dist/kairo/browser',
  server: {
    // Permite chamar http://localhost:5080 via adb reverse nos testes locais
    // e tambem https:// em producao sem bloqueio de Mixed Content.
    androidScheme: 'http'
  },
  android: {
    allowMixedContent: false,
    captureInput: true,
    webContentsDebuggingEnabled: false
  },
  plugins: {
    LocalNotifications: {
      smallIcon: 'ic_stat_icon_config_sample',
      iconColor: '#2563EB'
    }
  }
};

export default config;
