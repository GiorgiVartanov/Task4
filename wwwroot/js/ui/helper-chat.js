import { askHelper } from "../api/ask-helper.js"
import { gameState } from "../state/game-state.js"
import { domElements } from "./dom-elements.js"

const conversationHistory = []
let conversationGeneration = 0

export const clearHelperChat = () => {
  conversationGeneration++
  conversationHistory.length = 0
  domElements.helperMessages.replaceChildren()
  domElements.helperInput.value = ""
  domElements.helperError.textContent = ""
  domElements.helperError.classList.add("hidden")
}

const appendMessage = (role, content) => {
  const wrapper = document.createElement("div")
  wrapper.className = role === "user" ? "chat chat-end" : "chat chat-start"
  const bubble = document.createElement("div")
  bubble.className = role === "user" ? "chat-bubble chat-bubble-primary" : "chat-bubble"
  bubble.textContent = content
  wrapper.appendChild(bubble)
  domElements.helperMessages.appendChild(wrapper)
  domElements.helperMessages.scrollTop = domElements.helperMessages.scrollHeight
}

export const initializeHelperChat = () => {
  domElements.openHelperButton.addEventListener("click", () => {
    domElements.helperDialog.showModal()
    domElements.helperInput.focus()
  })
  domElements.helperDialog.addEventListener("click", (event) => {
    if (event.target === domElements.helperDialog) domElements.helperDialog.close()
  })
  domElements.helperInput.addEventListener("keydown", (event) => {
    if (event.key === "Enter" && !event.shiftKey && !event.isComposing) {
      event.preventDefault()

      if (!domElements.helperSendButton.disabled) domElements.helperForm.requestSubmit()
    }
  })
  domElements.helperForm.addEventListener("submit", async (event) => {
    event.preventDefault()
    const question = domElements.helperInput.value.trim()

    if (!question || domElements.helperSendButton.disabled) return

    domElements.helperInput.value = ""
    appendMessage("user", question)
    conversationHistory.push({ role: "user", content: question })
    const requestGeneration = conversationGeneration
    domElements.helperSendButton.disabled = true
    domElements.helperSendButton.innerHTML = '<span class="loading loading-spinner"></span>'
    domElements.helperError.classList.add("hidden")

    try {
      const response = await askHelper(
        question,
        gameState.moveTitles,
        gameState.playerScore,
        gameState.computerScore,
        gameState.recentRounds,
        conversationHistory.slice(0, -1).slice(-6),
      )
      if (requestGeneration === conversationGeneration) {
        const answer = typeof response.answer === "string" ? response.answer.trim() : ""
        const displayAnswer =
          answer ||
          "I couldn't form an answer just now. Try asking about the current score, moves, rules, recent rounds, or strategy."
        appendMessage("assistant", displayAnswer)
        conversationHistory.push({ role: "assistant", content: displayAnswer })
      }
    } catch (error) {
      if (requestGeneration === conversationGeneration) {
        domElements.helperError.textContent = error.message
        domElements.helperError.classList.remove("hidden")
      }
    } finally {
      domElements.helperSendButton.disabled = false
      domElements.helperSendButton.textContent = "Send"
    }
  })
}
