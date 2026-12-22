import { RECENT_ROUND_HISTORY_MAX_COUNT } from "../constants/game-constants.js"
import { ROUND_RESULT_BASE_CLASSES, ROUND_RESULT_STYLES } from "../constants/round-result-styles.js"
import { revealRound } from "../api/reveal-round.js"
import { startRound } from "../api/start-round.js"
import { gameState } from "../state/game-state.js"
import { domElements } from "./dom-elements.js"

const showError = (error) => {
  domElements.requestError.textContent = error.message
  domElements.requestError.classList.remove("hidden")
}

const clearError = () => {
  domElements.requestError.classList.add("hidden")
}

const shortenMoveTitle = (title) => {
  return title.length > 20 ? `${title.slice(0, 20)}…` : title
}

export const prepareRound = async () => {
  gameState.currentRound = null
  Array.from(domElements.moveButtons.children).forEach((button) => {
    button.disabled = true
  })

  try {
    gameState.currentRound = await startRound(gameState.moveTitles)
    Array.from(domElements.moveButtons.children).forEach((button) => {
      button.disabled = false
    })
    clearError()
  } catch (error) {
    showError(error)
  }
}

const playRound = async (playerMoveIndex) => {
  if (!gameState.currentRound) return

  const committedRound = gameState.currentRound
  Array.from(domElements.moveButtons.children).forEach((button) => {
    button.disabled = true
  })

  try {
    const result = await revealRound(committedRound.roundId, playerMoveIndex)
    const playerMoveTitle = gameState.moveTitles[playerMoveIndex]
    domElements.playerChoice.textContent = shortenMoveTitle(playerMoveTitle)
    domElements.playerChoice.title = playerMoveTitle
    domElements.computerChoice.textContent = shortenMoveTitle(result.computerMoveTitle)
    domElements.computerChoice.title = result.computerMoveTitle

    if (result.outcome === "win") gameState.playerScore++
    if (result.outcome === "lose") gameState.computerScore++
    gameState.recentRounds.push({
      playerMoveTitle,
      computerMoveTitle: result.computerMoveTitle,
      outcome: result.outcome,
    })

    if (gameState.recentRounds.length > RECENT_ROUND_HISTORY_MAX_COUNT) gameState.recentRounds.shift()

    renderScores()
    const style = ROUND_RESULT_STYLES[result.outcome]
    domElements.roundResult.textContent = style.message
    domElements.roundResult.className = `${ROUND_RESULT_BASE_CLASSES} ${style.colorClass}`
    await prepareRound()
  } catch (error) {
    showError(error)
    await prepareRound()
  }
}

export const renderScores = () => {
  domElements.playerScore.textContent = gameState.playerScore
  domElements.computerScore.textContent = gameState.computerScore
}

export const renderMoveButtons = () => {
  domElements.moveButtons.replaceChildren()
  gameState.moveTitles.forEach((moveTitle, moveIndex) => {
    const moveButton = document.createElement("button")
    moveButton.className = "move-choice-button btn btn-primary btn-lg"
    moveButton.textContent = shortenMoveTitle(moveTitle)
    moveButton.title = moveTitle
    moveButton.disabled = !gameState.currentRound
    moveButton.addEventListener("click", () => playRound(moveIndex))
    domElements.moveButtons.appendChild(moveButton)
  })
}
