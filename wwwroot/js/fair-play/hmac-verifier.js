export const verifyCommitment = async (keyHex, committedMessage, commitment) => {
  if (!globalThis.crypto?.subtle) return null

  const keyBytes = Uint8Array.from(keyHex.match(/.{2}/g) ?? [], (byte) => Number.parseInt(byte, 16))
  const importedKey = await crypto.subtle.importKey(
    "raw",
    keyBytes,
    { name: "HMAC", hash: "SHA-256" },
    false,
    ["sign"],
  )
  const signature = await crypto.subtle.sign(
    "HMAC",
    importedKey,
    new TextEncoder().encode(committedMessage),
  )
  const calculatedCommitment = Array.from(new Uint8Array(signature), (byte) =>
    byte.toString(16).padStart(2, "0"),
  ).join("")

  return calculatedCommitment === commitment
}