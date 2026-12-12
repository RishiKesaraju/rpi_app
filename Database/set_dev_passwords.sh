#!/bin/bash
# Sets the same DEVELOPMENT password for users 1..N through the API's dev-only endpoint.
# Usage:  bash set_dev_passwords.sh 9
# The API must be running (dotnet run --launch-profile http). Never use this password for real accounts.
COUNT="${1:-9}"
PASSWORD="${DEV_PASSWORD:-Welcome2026!}"
for id in $(seq 1 "$COUNT"); do
  code=$(curl -s -o /dev/null -w "%{http_code}" -X POST http://localhost:5231/api/dev/credentials \
    -H "Content-Type: application/json" -d "{\"userId\":$id,\"password\":\"$PASSWORD\"}")
  echo "user $id -> HTTP $code   (204 = password set, 404 = no such user)"
done
echo "Done. Sign in with the user's email and: $PASSWORD"
