// ⚠️ Use your own private key (test only!)
const privateKey = "27aff17faef0da56dd7e1314f9f9c43737aee891927054bced04e1e5d8c1d97e";
const provider = new ethers.JsonRpcProvider("https://holesky.drpc.org");
const signer = new ethers.Wallet(privateKey, provider);

document.getElementById("signChallenge").onclick = async () => {
  const challenge = document.getElementById("challenge").value;

  if (!challenge) {
    document.getElementById("output").textContent = "❌ Please enter the challenge message.";
    return;
  }

  try {
    const signature = await signer.signMessage(challenge);
    document.getElementById("output").textContent = `✅ Signature:\n${signature}`;
  } catch (err) {
    document.getElementById("output").textContent = `❌ Error signing: ${err.message}`;
  }
};
