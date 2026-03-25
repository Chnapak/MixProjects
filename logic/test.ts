import * as crypto from 'crypto';

for (let i = 0; i < 100; i++) {
    console.log(generateRandomPassword(13))
}

function generateRandomPassword(length: number): string {
    // All allowed characters
    const chars = '0123456789';
    
    // Insecure function for generating random bytes. Don't use it in production!
    const randomBytes = crypto.randomBytes(length);
    let password = '';

    for (let i = 0; i < length; i++) {
        const randomIndex = randomBytes[i] % chars.length; // Ensure the index is within the bounds of the chars string
        password += chars[randomIndex];
    }

    return password;
}

function hashWithMD5(password: string): string {
    return crypto.createHash('md5').update(password).digest('hex');
}

function post(res) {
    if (downloadTimestamp == null || downloadTimestamp + ANSWER_TIME_LENGTH < Date.now()) {
        return res.status(400).send("request was too late"); // Reject if the response took too long
    }
}