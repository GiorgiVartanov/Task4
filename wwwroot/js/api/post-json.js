import { API_HEADER_NAME } from "../constants/api-constants.js"

export const postJson = async (url, body) => {
  const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value
  const response = await fetch(url, {
    method: "POST",
    headers: { "Content-Type": "application/json", [API_HEADER_NAME]: token ?? "" },
    body: JSON.stringify(body),
  })
  const result = await response.json().catch(() => ({}))

  if (!response.ok) throw new Error(result.error ?? "The request failed.")

  return result
}