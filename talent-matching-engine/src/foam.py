import foam
from foam.django import DjangoInstrumentation
from foam.celery import CeleryInstrumentation

foam.init(
    service_name="talent-matching-engine",
    is_production=settings.ENVIRONMENT == "production",
    api_key=settings.FOAM_API_KEY,
    additional_instrumentations=[
        DjangoInstrumentation(),
        CeleryInstrumentation()
    ]
)