# Uncrackable 2 Final FINAL
We dont talk about Uncrackable 1.

## About Uncrackable 2
I want to build a passowrd manager application. It will be using SQLite as a adatabase and be built in .Net.
I intend to have following features:
* Ability to assign multiple username, password, password versions per site.
* Ability to generate totp of sites. (with internet standards)
* Ability to export data 
Everything must be encrypted

### Usage Context:
* It is for me only.
* I will create a wrapper with api endpoint if i need to access password from multiple device. But currently, i dont need access from multiple device.
* It is stritly staying in one machine

### What if:
* I will regularly backup my database to cloud. Thats why it needs to be encrypted.
* I think i will manually copy sqlite db file. I dont have syncying mechanism as on now and i dont really need one rignt how anyway.

### Access Pattern:
* I don't know access pattern. I think i will copy.


### Encryption unlock:
* If i have a key for my device in environment variable, i have to type in master password to generate encryption key. That key will be used to decrypt too.
* I Intend to use passwordless thing later on.. like windoes hello or ubikey. But not yet.  

I do understand backups are 100% my responsibility and device switching means mobing entire database as well

## Defination of Security
### Encryption
- **Rest Encryption**: File Encryption will be done by SQLChiper. (Or something like that). Encryption key is needed to even open a db.
- **Data Encryption**: Data will be encrypted by AES. (Or something like that). Encryption per field.