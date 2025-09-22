
## Features
- `POST /api/math`
- JWT Bearer Authentication
- Header `X-ArithmeticOp-ID` required
- Caching with IMemoryCache (30s)
- Mockoon external call on cache miss
- Kafka event publishing
- Logging & Error handling middleware

## Run with Docker Compose
```bash
docker-compose up --build



log in with 
userName:test
password:1234 


