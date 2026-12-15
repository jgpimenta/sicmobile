function base64url(bytes: Uint8Array): string {
  let texto = '';
  bytes.forEach(b => (texto += String.fromCharCode(b)));
  return btoa(texto).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

/** Valor aleatório em base64url. Com 32 bytes, o verifier tem 43 caracteres (mínimo do PKCE). */
export function gerarAleatorio(bytes = 32): string {
  return base64url(crypto.getRandomValues(new Uint8Array(bytes)));
}

/** code_challenge = BASE64URL(SHA256(verifier)). */
export async function gerarChallenge(verifier: string): Promise<string> {
  const hash = await crypto.subtle.digest('SHA-256', new TextEncoder().encode(verifier));
  return base64url(new Uint8Array(hash));
}