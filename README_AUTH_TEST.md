# Login (UserCredentials) - how to test

1. Unzip over your project root (the folder that contains RpiApi, RpiWeb, Database):
       unzip -o ~/Downloads/rpi-auth.zip
2. Database: if dbo.UserCredentials does not exist in your RPI database yet, run
   Database/002_UserCredentials_existing_database.sql once. (DB (1).sql is the from-scratch script,
   with the table now placed after Users.)
3. Restart the API:   cd RpiApi/Rpi.Api && dotnet run --launch-profile http
4. Set dev passwords: bash Database/set_dev_passwords.sh 9
5. Web:               cd RpiWeb && npm start      then open http://localhost:4200 and sign in
   (email + the dev password; the "Development login" link below the form is only there under npm start)
