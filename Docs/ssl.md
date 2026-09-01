# SSL

## Create dev cert

### Linux

> dotnet dev-cers https --export-path ~/.aspnet/https/localhost.pfx --password "Password@12345#"

> dotnet dev-certs https --export-path ${HOME}/.aspnet/https/localhost.pfx --password "Password@12345#"

> dotnet dev-certs https --trust

default directory:
~/.dotnet/corefx/cryptography/x509stores/my/

suggested directory:
~/.aspnet/https/

## mkcert

https://github.com/FiloSottile/mkcert

> mkcert -install
Created a new local CA 💥
The local CA is now installed in the system trust store! ⚡️
The local CA is now installed in the Firefox trust store (requires browser restart)! 🦊


> mkcert localhost 127.0.0.1 ::1
> 
> mkcert localhost 127.0.0.1 192.168.0.64 ::1

> mkcert example.com "*.example.com" example.test localhost 127.0.0.1 ::1

Created a new certificate valid for the following names 📜
 - "example.com"
 - "*.example.com"
 - "example.test"
 - "localhost"
 - "127.0.0.1"
 - "::1"

The certificate is at "./example.com+5.pem" and the key at "./example.com+5-key.pem" ✅
Chrome and Firefox screenshot

get ca root cert path:
> mkcert -CAROOT

## Trust Cert

### fedora

https://docs.fedoraproject.org/en-US/quick-docs/using-shared-system-certificates/

add cert to path:
> sudo trust anchor panda-nas.pem

ensures that the certificate bundles in application-specific formats, such as Java keystore, are regenerated: 
> sudo update-ca-trust

list client certs:
> trust list --purpose=client-auth

directories:

for trust anchors:
- /usr/share/pki/ca-trust-source/anchors/
- /etc/pki/ca-trust/source/anchors/ (here)

for distrusted certificates:
- /usr/share/pki/ca-trust-source/blocklist/
- /etc/pki/ca-trust/source/blocklist/

for certificates in the extended BEGIN TRUSTED file format:
- /usr/share/pki/ca-trust-source/
- /etc/pki/ca-trust/source/ (here)

### ubuntu

~/.aspnet/https/ 
localhost.pfx to add to asp.net app

/usr/local/share/ca-certificates/
dotnet-devcert.crt

/usr/lib/ssl/certs/
*.pem link to dotnet-devcert.crt (not needed?)
ca-certificates.crt (merged into?)

~/.dotnet/corefx/cryptography/x509stores/my/
thumb.pfx file (not needed?)

~/.aspnet/dev-certs/trust 
pem file (not needed)

### Android 

settings > security and privacy > more security and privacy > encryption and credentials > install a certificate 