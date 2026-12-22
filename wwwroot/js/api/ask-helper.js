import { API_HANDLER_URLS } from "../constants/api-constants.js"
import { postJson } from "./post-json.js"

export const askHelper = (question, moveTitles, conversationHistory) =>
  postJson(API_HANDLER_URLS.askHelper, { question, moveTitles, conversationHistory })