import foam
from foam.django import DjangoInstrumentation

foam.init(
    service_name="workforce-ai-service",
    is_production=settings.ENVIRONMENT == "production",
    api_key=settings.FOAM_API_KEY,
    additional_instrumentations=[DjangoInstrumentation()]
)