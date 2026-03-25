"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var crypto = require("crypto");
for (var i = 0; i < 100; i++) {
    console.log(generateRandomPassword(13));
}
function generateRandomPassword(length) {
    // All allowed characters
    var chars = '0123456789';
    // Insecure function for generating random bytes. Don't use it in production!
    var randomBytes = crypto.randomBytes(length);
    var password = '';
    for (var i = 0; i < length; i++) {
        var randomIndex = randomBytes[i] % chars.length; // Ensure the index is within the bounds of the chars string
        password += chars[randomIndex];
    }
    return password;
}
