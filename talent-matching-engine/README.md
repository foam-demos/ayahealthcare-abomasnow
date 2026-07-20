# Talent Matching Engine

Real-time matching service using Django and Celery for async job processing. Matches clinicians to open positions based on skills, location, preferences, and facility requirements. Integrates with workforce AI service for ML-powered recommendations.

**Stack:** Python 3.11, Django 4.2, Celery, PostgreSQL, Redis, RabbitMQ  
**Run locally:** `python manage.py runserver` and `celery -A matching_engine worker`