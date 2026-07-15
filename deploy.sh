#!/usr/bin/env bash
# Deploy do bot-lembrete: git pull + rebuild + up do container.
# Uso: ./deploy.sh   (rodar na raiz do repo)
set -euo pipefail

cd "$(dirname "$0")"

echo "==> git pull"
git pull --ff-only

echo "==> derrubando container atual"
docker compose down

echo "==> build + up"
docker compose up -d --build

echo "==> aguardando healthcheck"
name="bot-lembrete"
for i in $(seq 1 20); do
    status="$(docker inspect --format '{{.State.Health.Status}}' "$name" 2>/dev/null || echo missing)"
    echo "    [$i] health=$status"
    case "$status" in
        healthy) echo "==> OK: $name healthy"; break ;;
        missing) echo "!! container $name nao encontrado"; exit 1 ;;
    esac
    [ "$i" -eq 20 ] && { echo "!! timeout esperando healthy"; docker logs --tail 30 "$name"; exit 1; }
    sleep 3
done

echo "==> limpando imagens antigas"
docker image prune -f >/dev/null

docker ps --filter "name=$name" --format 'table {{.Names}}\t{{.Status}}\t{{.Ports}}'
