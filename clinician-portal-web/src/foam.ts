import * as foam from '@foam-ai/browser-opentelemetry';
import { environment } from './environments/environment';

foam.init({
  serviceName: 'clinician-portal-web',
  isProduction: environment.production,
  apiKey: `Bearer ${environment.foamApiKey}`,
  captureUserInteractions: true,
  captureNavigationEvents: true
});