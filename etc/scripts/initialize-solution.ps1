abp install-libs

cd src/Socs.Cms.Research.DbMigrator && dotnet run && cd -



cd src/Socs.Cms.Research.Web && dotnet dev-certs https -v -ep openiddict.pfx -p config.auth_server_default_pass_phrase 


exit 0