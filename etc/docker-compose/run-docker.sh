#!/bin/bash

if [[ ! -d certs ]]
then
    mkdir certs
    cd certs/
    if [[ ! -f localhost.pfx ]]
    then
        dotnet dev-certs https -v -ep localhost.pfx -p b3143a52-a7cd-45da-ba6a-060928e5bd51 -t
    fi
    cd ../
fi

docker-compose up -d
