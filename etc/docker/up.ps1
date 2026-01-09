docker network create research --label=research
docker-compose -f containers/redis.yml up -d
exit $LASTEXITCODE