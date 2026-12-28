(() => {
  "use strict";

  // --- Translations (EN / FA) ---
  const I18N = {
    en: {
      pageTitle: "Shatranj — Play Chess Online & Puzzles",
      brandName: "Shatranj",
      backToLobby: "Back to Home",
      langToggle: "فارسی",
      skinClassic: "Classic",
      skinWood: "Wood",
      skinOcean: "Ocean",
      skinMidnight: "Midnight",
      skinChanged: "Board style: {name}",
      tabPlay: "Play",
      tabDaily: "Daily Puzzle",
      tabRoadmap: "Puzzles (0 → GM)",
      heroTitle: "Play Chess Anytime",
      heroSubtitle: "Challenge a friend, practice against the computer, or solve 240 fun puzzles from beginner to grandmaster.",
      yourName: "Your Name",
      enterName: "Enter your name",
      defaultPlayer: "Player",
      timeControl: "Game Clock",
      playAs: "Play As",
      colorRandom: "Random",
      colorWhite: "White",
      colorBlack: "Black",
      botDifficulty: "Computer Level",
      botEasy: "Easy",
      botMedium: "Medium",
      botHard: "Hard",
      quickMatch: "Find an Opponent",
      createInvite: "Play with a Friend",
      playBot: "Play vs Computer",
      cancel: "Cancel",
      joinCodePlaceholder: "Paste invite code",
      openGame: "Join",
      liveGames: "Games Waiting & Live",
      refresh: "Refresh",
      noActiveGames: "No games right now. Start one and invite a friend!",
      waitingOpponentShort: "Waiting for a friend",
      liveMoves: "Playing · {count} moves",
      join: "Join",
      watch: "Watch",
      turn: "Turn",
      gameLabel: "Game",
      lobby: "Home",
      spectating: "Watching",
      playingAsWhite: "You are White",
      playingAsBlack: "You are Black",
      waitingForOpponent: "Waiting for your friend to join...",
      whiteToMove: "White's turn",
      blackToMove: "Black's turn",
      checkSuffix: " — Check!",
      openSeatAvailable: "A seat is open in this game.",
      joinGame: "Join Game",
      joinedAs: "You joined as {color}!",
      shareInviteLink: "Send this link to a friend to play:",
      copy: "Copy",
      inviteCopied: "Link copied!",
      opponentOfferedDraw: "Your opponent offered a draw.",
      acceptDraw: "Accept Draw",
      moveHistory: "Moves",
      noMovesYet: "No moves yet.",
      flipBoard: "Flip",
      offerDraw: "Draw",
      drawOffered: "Draw Sent",
      drawAgreed: "It's a draw!",
      drawSent: "Draw offer sent.",
      resign: "Resign",
      confirmResign: "Are you sure you want to resign?",
      promotePawn: "Choose a piece",
      wsTitle: "Live connection: {status}",
      waitingInQueue: "Looking for an opponent ({tc})...",
      dailyBadge: "DAILY PUZZLE",
      solveDaily: "Solve Today's Puzzle",
      dailyMeta: "{date} · {theme}",
      roadmapProgress: "Your Progress",
      estimatedElo: "Puzzle Rating",
      randomPuzzle: "🎲 Surprise Me",
      hideSolved: "Hide solved",
      allThemes: "All",
      showAllCount: "Show all ({count})",
      showLess: "Show less",
      noFilterMatches: "No puzzles match this filter.",
      roadmapBtn: "Puzzles",
      hint: "Hint",
      retry: "Try Again",
      nextPuzzle: "Next Puzzle →",
      findBestMoveWhite: "Find the best move for White!",
      findBestMoveBlack: "Find the best move for Black!",
      puzzleCorrect: "Nice move! Keep going...",
      puzzleWrong: "Not quite — give it another try!",
      puzzleWrongHearts: "Wrong move! {left} heart(s) left.",
      puzzleLostDaily: "You lost today's puzzle! Here is the solution.",
      puzzleSolved: "Solved! Awesome job!",
      puzzleSolvedDaily: "Daily puzzle solved! Streak updated!",
      tabLeaderboard: "Rankings",
      tabAdmin: "Admin",
      signIn: "Sign In",
      logout: "Sign Out",
      loginTab: "Sign In",
      registerTab: "Create Account",
      usernameLabel: "Username",
      passwordLabel: "Password",
      leaderboardTitle: "Top Players & Ranks",
      gameEloTab: "Game Rating",
      puzzleEloTab: "Puzzle Rating",
      colPlayer: "Player",
      colRole: "Badge",
      colRank: "Rank",
      colElo: "Rating",
      colRecord: "W / L / D",
      colAction: "Action",
      adminTitle: "Manage Players",
      adminHint: "Update player badges and ratings.",
      save: "Save",
      saved: "Saved!",
      signedInAs: "Welcome, {name}!",
      signedOut: "You signed out.",
      toggleSound: "Sound on/off",
      soundOn: "Sound on",
      soundOff: "Sound muted",
      roles: { Guest: "Guest", Player: "Player", Moderator: "Moderator", Admin: "Admin" },
      outcomes: {
        Ongoing: "In progress",
        WhiteWinsByCheckmate: "White wins by checkmate",
        BlackWinsByCheckmate: "Black wins by checkmate",
        DrawByStalemate: "Draw by stalemate",
        DrawByFiftyMoveRule: "Draw by 50-move rule",
        DrawByThreefoldRepetition: "Draw by threefold repetition",
        DrawByInsufficientMaterial: "Draw by insufficient material",
        WhiteWinsByResignation: "White wins by resignation",
        BlackWinsByResignation: "Black wins by resignation",
        WhiteWinsByTimeout: "White wins on time",
        BlackWinsByTimeout: "Black wins on time",
        DrawByAgreement: "Draw by agreement"
      }
    },
    fa: {
      pageTitle: "شطرنج — بازی آنلاین و معماها",
      brandName: "شطرنج",
      backToLobby: "بازگشت به خانه",
      langToggle: "EN",
      skinClassic: "کلاسیک",
      skinWood: "چوبی",
      skinOcean: "اقیانوسی",
      skinMidnight: "نیمه‌شب",
      skinChanged: "طرح صفحه: {name}",
      tabPlay: "بازی",
      tabDaily: "معمای روز",
      tabRoadmap: "معماها (مبتدی تا استاد)",
      heroTitle: "هر زمان شطرنج بازی کنید",
      heroSubtitle: "با دوستانتان بازی کنید، با کامپیوتر تمرین کنید، یا ۲۴۰ معمای جذاب از مبتدی تا استادبزرگ حل کنید.",
      yourName: "نام شما",
      enterName: "نام خود را وارد کنید",
      defaultPlayer: "بازیکن",
      timeControl: "زمان بازی",
      playAs: "رنگ مهره",
      colorRandom: "تصادفی",
      colorWhite: "سفید",
      colorBlack: "سیاه",
      botDifficulty: "سطح کامپیوتر",
      botEasy: "آسان",
      botMedium: "متوسط",
      botHard: "سخت",
      quickMatch: "پیدا کردن حریف",
      createInvite: "بازی با دوست",
      playBot: "بازی با کامپیوتر",
      cancel: "انصراف",
      joinCodePlaceholder: "کد دعوت را وارد کنید",
      openGame: "ورود",
      liveGames: "بازی‌های آماده و در حال جریان",
      refresh: "بروزرسانی",
      noActiveGames: "الان بازی فعالی نیست. یک بازی بسازید و دوستتان را دعوت کنید!",
      waitingOpponentShort: "در انتظار دوست",
      liveMoves: "در حال بازی · {count} حرکت",
      join: "ورود",
      watch: "تماشا",
      turn: "نوبت",
      gameLabel: "بازی",
      lobby: "خانه",
      spectating: "تماشاگر",
      playingAsWhite: "شما مهره سفید هستید",
      playingAsBlack: "شما مهره سیاه هستید",
      waitingForOpponent: "منتظر پیوستن دوستتان...",
      whiteToMove: "نوبت سفید",
      blackToMove: "نوبت سیاه",
      checkSuffix: " — کیش!",
      openSeatAvailable: "یک جای خالی در این بازی وجود دارد.",
      joinGame: "پیوستن به بازی",
      joinedAs: "با مهره {color} وارد شدید!",
      shareInviteLink: "این لینک را برای دوستتان بفرستید:",
      copy: "کپی",
      inviteCopied: "لینک کپی شد!",
      opponentOfferedDraw: "حریف پیشنهاد مساوی داده است.",
      acceptDraw: "پذیرش مساوی",
      moveHistory: "حرکت‌ها",
      noMovesYet: "هنوز حرکتی انجام نشده.",
      flipBoard: "چرخاندن",
      offerDraw: "مساوی",
      drawOffered: "ارسال شد",
      drawAgreed: "بازی مساوی شد!",
      drawSent: "پیشنهاد مساوی فرستاده شد.",
      resign: "انصراف",
      confirmResign: "مطمئن هستید می‌خواهید انصراف دهید؟",
      promotePawn: "یک مهره انتخاب کنید",
      wsTitle: "اتصال زنده: {status}",
      waitingInQueue: "در حال پیدا کردن حریف ({tc})...",
      dailyBadge: "معمای روز",
      solveDaily: "حل معمای امروز",
      dailyMeta: "{date} · {theme}",
      roadmapProgress: "پیشرفت شما",
      estimatedElo: "امتیاز معما",
      randomPuzzle: "🎲 معمای تصادفی",
      hideSolved: "مخفی کردن حل‌شده‌ها",
      allThemes: "همه",
      showAllCount: "نمایش همه ({count})",
      showLess: "نمایش کمتر",
      noFilterMatches: "معمایی با این فیلتر پیدا نشد.",
      roadmapBtn: "معماها",
      hint: "راهنمایی",
      retry: "تلاش دوباره",
      nextPuzzle: "معمای بعدی ←",
      findBestMoveWhite: "بهترین حرکت برای سفید را پیدا کنید!",
      findBestMoveBlack: "بهترین حرکت برای سیاه را پیدا کنید!",
      puzzleCorrect: "آفرین! ادامه دهید...",
      puzzleWrong: "درست نبود — دوباره امتحان کنید!",
      puzzleWrongHearts: "اشتباه بود! {left} قلب باقی مانده.",
      puzzleLostDaily: "امروز باختید! این هم راه‌حل کامل معما.",
      puzzleSolved: "آفرین! معما حل شد!",
      puzzleSolvedDaily: "معمای روز حل شد! رکوردتان ثبت شد!",
      tabLeaderboard: "برترین‌ها",
      tabAdmin: "مدیریت",
      signIn: "ورود",
      logout: "خروج",
      loginTab: "ورود",
      registerTab: "ثبت‌نام",
      usernameLabel: "نام کاربری",
      passwordLabel: "رمز عبور",
      leaderboardTitle: "بازیکنان برتر و رنک‌ها",
      gameEloTab: "امتیاز بازی",
      puzzleEloTab: "امتیاز معما",
      colPlayer: "بازیکن",
      colRole: "نقش",
      colRank: "رنک",
      colElo: "امتیاز",
      colRecord: "برد / باخت / مساوی",
      colAction: "عملیات",
      adminTitle: "مدیریت بازیکنان",
      adminHint: "ویرایش نقش و امتیاز بازیکنان.",
      save: "ذخیره",
      saved: "ذخیره شد!",
      signedInAs: "خوش آمدید، {name}!",
      signedOut: "از حساب خارج شدید.",
      toggleSound: "روشن/خاموش کردن صدا",
      soundOn: "صدا روشن است",
      soundOff: "صدا بی‌صدا شد",
      roles: { Guest: "مهمان", Player: "بازیکن", Moderator: "ناظر", Admin: "ادمین" },
      outcomes: {
        Ongoing: "در حال جریان",
        WhiteWinsByCheckmate: "سفید با کیش‌مات برنده شد",
        BlackWinsByCheckmate: "سیاه با کیش‌مات برنده شد",
        DrawByStalemate: "تساوی با پات",
        DrawByFiftyMoveRule: "تساوی با قانون ۵۰ حرکت",
        DrawByThreefoldRepetition: "تساوی با تکرار سه‌گانه",
        DrawByInsufficientMaterial: "تساوی به دلیل کمبود مهره",
        WhiteWinsByResignation: "سفید برنده شد (انصراف سیاه)",
        BlackWinsByResignation: "سیاه برنده شد (انصراف سفید)",
        WhiteWinsByTimeout: "سفید برنده شد (اتمام زمان)",
        BlackWinsByTimeout: "سیاه برنده شد (اتمام زمان)",
        DrawByAgreement: "تساوی با توافق"
      }
    }
  };

  function t(key, vars = {}) {
    const dict = I18N[state.lang] || I18N.en;
    let str = dict[key] ?? I18N.en[key] ?? key;
    for (const [k, v] of Object.entries(vars)) {
      str = str.replace(`{${k}}`, String(v));
    }
    return str;
  }

  function translateOutcome(outcomeKey, fallback) {
    const dict = I18N[state.lang] || I18N.en;
    return dict.outcomes?.[outcomeKey] || fallback || outcomeKey;
  }

  // Crisp Staunton-inspired inline SVGs
  function pieceSvg(fenChar) {
    const isWhite = fenChar === fenChar.toUpperCase();
    const fill = isWhite ? "#ffffff" : "#181c24";
    const stroke = isWhite ? "#1e2430" : "#e2e8f0";
    const detail = isWhite ? "#1e2430" : "#cbd5e1";
    const type = fenChar.toLowerCase();

    const shapes = {
      p: `<circle cx="22.5" cy="14" r="4.5" fill="${fill}" stroke="${stroke}" stroke-width="2"/>
          <path d="M16 23c0-3 2.5-5 6.5-5s6.5 2 6.5 5c0 2-1.5 3.5-2.5 4.5 2 2 4.5 5.5 5 9.5h-18c.5-4 3-7.5 5-9.5-1-1-2.5-2.5-2.5-4.5z" fill="${fill}" stroke="${stroke}" stroke-width="2" stroke-linejoin="round"/>
          <rect x="11" y="36" width="23" height="4" rx="1.5" fill="${fill}" stroke="${stroke}" stroke-width="2"/>`,
      r: `<path d="M11 36h23v4H11zM14 32h17l1 4H13zM15 16h15v16H15z" fill="${fill}" stroke="${stroke}" stroke-width="2" stroke-linejoin="round"/>
          <path d="M12 10h5v4h3v-4h5v4h3v-4h5v7H12z" fill="${fill}" stroke="${stroke}" stroke-width="2" stroke-linejoin="round"/>`,
      n: `<path d="M12 37h21v3H12z" fill="${fill}" stroke="${stroke}" stroke-width="2"/>
          <path d="M15 37c1-7 4-10 7-13-2 1-5 2-7 1-2-1-2-4 0-6l5-6c1-2 1-4 3-5 1 2 2 3 4 3 4 1 7 5 7 12 0 5-2 10-4 14H15z" fill="${fill}" stroke="${stroke}" stroke-width="2" stroke-linejoin="round"/>
          <circle cx="20.5" cy="17" r="1.4" fill="${detail}"/>`,
      b: `<circle cx="22.5" cy="9" r="2.6" fill="${fill}" stroke="${stroke}" stroke-width="2"/>
          <path d="M15 32c-2-5 1-14 7.5-19 6.5 5 9.5 14 7.5 19H15z" fill="${fill}" stroke="${stroke}" stroke-width="2" stroke-linejoin="round"/>
          <path d="M19 20l7 7M26 20l-7 7" stroke="${detail}" stroke-width="1.8" stroke-linecap="round"/>
          <path d="M12 35c3-2 7-2.5 10.5-2.5S30 33 33 35v4H12z" fill="${fill}" stroke="${stroke}" stroke-width="2" stroke-linejoin="round"/>`,
      q: `<circle cx="8" cy="13" r="2.2" fill="${fill}" stroke="${stroke}" stroke-width="1.8"/>
          <circle cx="15" cy="10" r="2.2" fill="${fill}" stroke="${stroke}" stroke-width="1.8"/>
          <circle cx="22.5" cy="8.5" r="2.2" fill="${fill}" stroke="${stroke}" stroke-width="1.8"/>
          <circle cx="30" cy="10" r="2.2" fill="${fill}" stroke="${stroke}" stroke-width="1.8"/>
          <circle cx="37" cy="13" r="2.2" fill="${fill}" stroke="${stroke}" stroke-width="1.8"/>
          <path d="M9 15l5 17h17l5-17-7 9-6.5-13-6.5 13-7-9z" fill="${fill}" stroke="${stroke}" stroke-width="2" stroke-linejoin="round"/>
          <rect x="12" y="34" width="21" height="5" rx="1.5" fill="${fill}" stroke="${stroke}" stroke-width="2"/>`,
      k: `<path d="M22.5 6v8M18.5 9.5h8" stroke="${stroke}" stroke-width="2.6" stroke-linecap="round"/>
          <path d="M14 33c-3-4-4-11 0-15 3-3 7-2 8.5 1 1.5-3 5.5-4 8.5-1 4 4 3 11 0 15H14z" fill="${fill}" stroke="${stroke}" stroke-width="2" stroke-linejoin="round"/>
          <rect x="12" y="34" width="21" height="5" rx="1.5" fill="${fill}" stroke="${stroke}" stroke-width="2"/>`
    };

    return `<svg viewBox="0 0 45 45" class="piece" draggable="true">${shapes[type] || ""}</svg>`;
  }

  // --- App State ---
  const state = {
    lang: localStorage.getItem("chess_lang") || "fa",
    skin: localStorage.getItem("chess_skin") || "classic",
    soundEnabled: localStorage.getItem("chess_sound") !== "off",
    lastGameMoveCount: 0,
    lastGameFinished: false,
    mode: "lobby",
    selectedTime: 180,
    selectedInc: 2,
    gameId: null,
    game: null,
    playerToken: null,
    myColor: "spectator",
    flipped: false,
    selectedSquare: null,
    pendingPromo: null,
    promoContext: "game", // "game" | "puzzle"
    ws: null,
    wsReconnectTimer: null,
    clockTimer: null,
    lastSyncPerfMs: 0,
    matchPollTimer: null,
    flagRequestedForVersion: -1,
    lastClusterStats: null,
    lastWsStatus: "offline",
    // Puzzle state
    roadmap: [],
    dailyPuzzle: null,
    puzzle: null,
    puzzleMoveIndex: 0,
    puzzleFen: "",
    puzzleSideToMove: "white",
    puzzleLegalMoves: {},
    puzzleLastFrom: null,
    puzzleLastTo: null,
    puzzleInCheck: false,
    puzzleSolved: false,
    puzzleMovesSan: [],
    puzzleFlipped: false,
    puzzleSelectedSq: null,
    puzzleHintSq: null,
    puzzleBusy: false,
    puzzleHearts: 3,
    puzzleFailed: false,
    // Auth, Roles & Leaderboard
    authToken: localStorage.getItem("chess_auth_token") || null,
    currentUser: null,
    authMode: "login",
    lbSort: "elo",
    puzzleThemeFilter: "all",
    puzzleHideSolved: false,
    expandedTiers: new Set()
  };

  // --- DOM Helpers ---
  const $ = (id) => document.getElementById(id);

  function showToast(msg) {
    const el = $("toast");
    el.textContent = msg;
    el.classList.remove("hidden");
    clearTimeout(showToast._t);
    showToast._t = setTimeout(() => el.classList.add("hidden"), 2600);
  }

  // --- Synthesized Web Audio Chess Sounds (zero external assets) ---
  let audioCtx = null;
  function getAudioCtx() {
    if (!state.soundEnabled) return null;
    if (!audioCtx) {
      const AC = window.AudioContext || window.webkitAudioContext;
      if (AC) audioCtx = new AC();
    }
    if (audioCtx && audioCtx.state === "suspended") {
      audioCtx.resume().catch(() => {});
    }
    return audioCtx;
  }

  function playTone(freq, duration, type = "triangle", gainPeak = 0.14, delay = 0) {
    const ctx = getAudioCtx();
    if (!ctx) return;
    const now = ctx.currentTime + delay;
    const osc = ctx.createOscillator();
    const gain = ctx.createGain();
    osc.type = type;
    osc.frequency.setValueAtTime(freq, now);
    gain.gain.setValueAtTime(0.0001, now);
    gain.gain.exponentialRampToValueAtTime(gainPeak, now + 0.01);
    gain.gain.exponentialRampToValueAtTime(0.0001, now + duration);
    osc.connect(gain);
    gain.connect(ctx.destination);
    osc.start(now);
    osc.stop(now + duration + 0.02);
  }

  const Sound = {
    move() { playTone(320, 0.075, "triangle", 0.15); playTone(165, 0.055, "sine", 0.09, 0.01); },
    capture() { playTone(210, 0.11, "sawtooth", 0.11); playTone(110, 0.09, "triangle", 0.14, 0.015); },
    castle() { playTone(300, 0.07, "triangle", 0.14, 0); playTone(390, 0.07, "triangle", 0.14, 0.085); },
    check() { playTone(660, 0.14, "sine", 0.12); playTone(880, 0.18, "triangle", 0.09, 0.07); },
    wrong() { playTone(170, 0.16, "sawtooth", 0.09, 0); playTone(135, 0.2, "sawtooth", 0.08, 0.09); },
    solved() {
      playTone(523.25, 0.14, "triangle", 0.13, 0);
      playTone(659.25, 0.14, "triangle", 0.13, 0.09);
      playTone(783.99, 0.16, "triangle", 0.13, 0.18);
      playTone(1046.5, 0.34, "sine", 0.15, 0.28);
    },
    click() { playTone(520, 0.035, "sine", 0.06); }
  };

  function renderSoundButton() {
    $("soundToggleBtn").textContent = state.soundEnabled ? "🔊" : "🔇";
  }

  function triggerShake(boardId) {
    const wrapper = $(boardId)?.closest(".board-wrapper");
    if (!wrapper) return;
    wrapper.classList.remove("shake");
    void wrapper.offsetWidth;
    wrapper.classList.add("shake");
  }

  function launchConfetti() {
    const layer = document.createElement("div");
    layer.className = "confetti-layer";
    const colors = ["#10b981", "#3b82f6", "#f59e0b", "#ef4444", "#a855f7", "#38bdf8", "#facc15"];
    for (let i = 0; i < 34; i++) {
      const piece = document.createElement("div");
      piece.className = "confetti-piece";
      piece.style.left = `${Math.random() * 100}%`;
      piece.style.background = colors[i % colors.length];
      piece.style.setProperty("--drift", `${(Math.random() - 0.5) * 180}px`);
      piece.style.setProperty("--spin", `${(Math.random() - 0.5) * 720}deg`);
      piece.style.setProperty("--dur", `${1.3 + Math.random() * 1.1}s`);
      piece.style.animationDelay = `${Math.random() * 0.25}s`;
      layer.appendChild(piece);
    }
    document.body.appendChild(layer);
    setTimeout(() => layer.remove(), 2900);
  }

  function escapeHtml(s) {
    return String(s).replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
  }

  // --- Puzzle Local Progress Helpers ---
  function getSolvedSet() {
    try {
      return new Set(JSON.parse(localStorage.getItem("chess_puzzles_solved") || "[]"));
    } catch {
      return new Set();
    }
  }

  function markPuzzleSolved(puzzleId, isDaily, dailyDateUtc) {
    const solved = getSolvedSet();
    solved.add(puzzleId);
    localStorage.setItem("chess_puzzles_solved", JSON.stringify([...solved]));

    if (isDaily && dailyDateUtc) {
      const lastDate = localStorage.getItem("chess_last_daily_date");
      let streak = parseInt(localStorage.getItem("chess_daily_streak") || "0", 10);
      if (lastDate !== dailyDateUtc) {
        const prev = new Date(dailyDateUtc + "T00:00:00Z");
        prev.setUTCDate(prev.getUTCDate() - 1);
        const yesterday = prev.toISOString().slice(0, 10);
        streak = lastDate === yesterday ? streak + 1 : 1;
        localStorage.setItem("chess_daily_streak", String(streak));
        localStorage.setItem("chess_last_daily_date", dailyDateUtc);
      }
    }
  }

  function getDailyStreak() {
    return parseInt(localStorage.getItem("chess_daily_streak") || "0", 10);
  }

  function setActiveModeTab(mode) {
    state.mode = mode;
    document.querySelectorAll(".mode-tab").forEach((b) => {
      b.classList.toggle("active", b.dataset.mode === mode);
    });
  }

  function hideAllViews() {
    $("lobbyView").classList.add("hidden");
    $("gameView").classList.add("hidden");
    $("puzzleRoadmapView").classList.add("hidden");
    $("puzzleView").classList.add("hidden");
    $("leaderboardView").classList.add("hidden");
    $("adminView").classList.add("hidden");
  }

  function applySkin(skin, announce = false) {
    const valid = ["classic", "wood", "ocean", "midnight"];
    state.skin = valid.includes(skin) ? skin : "classic";
    document.body.dataset.skin = state.skin;
    localStorage.setItem("chess_skin", state.skin);

    document.querySelectorAll(".skin-swatch").forEach((btn) => {
      btn.classList.toggle("active", btn.dataset.skin === state.skin);
    });

    if (announce) {
      const labelKey = "skin" + state.skin.charAt(0).toUpperCase() + state.skin.slice(1);
      showToast(t("skinChanged", { name: t(labelKey) }));
    }
  }

  function applyLanguage(lang) {
    state.lang = lang === "fa" ? "fa" : "en";
    localStorage.setItem("chess_lang", state.lang);

    document.documentElement.lang = state.lang;
    document.documentElement.dir = state.lang === "fa" ? "rtl" : "ltr";
    document.title = t("pageTitle");

    $("langToggleBtn").textContent = t("langToggle");

    document.querySelectorAll("[data-i18n]").forEach((el) => {
      el.textContent = t(el.dataset.i18n);
    });
    document.querySelectorAll("[data-i18n-placeholder]").forEach((el) => {
      el.placeholder = t(el.dataset.i18nPlaceholder);
    });
    document.querySelectorAll("[data-i18n-title]").forEach((el) => {
      el.title = t(el.dataset.i18nTitle);
    });

    $("wsStatusDot").title = t("wsTitle", { status: state.lastWsStatus });

    if (state.mode === "game" && state.game) {
      renderAll();
    } else if (state.mode === "roadmap") {
      renderRoadmap();
    } else if (state.mode === "puzzle" && state.puzzle) {
      renderPuzzleAll();
    } else if (state.mode === "leaderboard") {
      loadLeaderboard();
    } else if (state.mode === "admin") {
      loadAdminUsers();
    } else {
      loadPublicGames();
    }
    renderAuthUi();
  }

  function getSavedToken(gameId) {
    return localStorage.getItem(`chess_token_${gameId}`) || null;
  }

  function saveToken(gameId, token, color) {
    localStorage.setItem(`chess_token_${gameId}`, token);
    if (color) localStorage.setItem(`chess_color_${gameId}`, color);
  }

  function getPlayerName() {
    const v = $("playerNameInput").value.trim();
    if (v) localStorage.setItem("chess_player_name", v);
    return v || t("defaultPlayer");
  }

  // --- API Helpers ---
  async function api(path, options = {}) {
    const headers = { "Content-Type": "application/json", ...(options.headers || {}) };
    if (state.playerToken) headers["X-Player-Token"] = state.playerToken;
    if (state.authToken) headers["Authorization"] = `Bearer ${state.authToken}`;
    const res = await fetch(path, { ...options, headers });
    const data = await res.json().catch(() => ({}));
    if (!res.ok) throw new Error(data.error || `HTTP ${res.status}`);
    return data;
  }

  // --- Auth, Roles, Ranks & Leaderboard ---
  function translateRole(role) {
    return (I18N[state.lang]?.roles?.[role]) || role;
  }

  function renderAuthUi() {
    const u = state.currentUser;
    $("openAuthBtn").classList.toggle("hidden", !!u);
    $("userPill").classList.toggle("hidden", !u);

    const canModerate = u && (u.role === "Admin" || u.role === "Moderator");
    $("tabAdmin").classList.toggle("hidden", !canModerate);

    if (u) {
      $("userPillRank").textContent = u.rank?.icon || "♟";
      $("userPillRank").title = state.lang === "fa" ? (u.rank?.nameFa || "") : (u.rank?.nameEn || "");
      $("userPillName").textContent = u.username;
      $("userPillElo").textContent = `${u.gameElo}`;
      const rChip = $("userPillRole");
      rChip.textContent = translateRole(u.role);
      rChip.className = `role-chip role-${u.role.toLowerCase()}`;
      if (!$("playerNameInput").value) $("playerNameInput").value = u.username;
    }
  }

  async function restoreSession() {
    if (!state.authToken) { renderAuthUi(); return; }
    try {
      state.currentUser = await api("/api/auth/me");
    } catch {
      state.authToken = null;
      state.currentUser = null;
      localStorage.removeItem("chess_auth_token");
    }
    renderAuthUi();
  }

  function openAuthModal(mode = "login") {
    state.authMode = mode;
    $("authTabLogin").classList.toggle("active", mode === "login");
    $("authTabRegister").classList.toggle("active", mode === "register");
    $("authSubmitBtn").textContent = mode === "login" ? t("loginTab") : t("registerTab");
    $("authModalTitle").textContent = mode === "login" ? t("loginTab") : t("registerTab");
    $("authError").classList.add("hidden");
    $("authModal").classList.remove("hidden");
    $("authUsername").focus();
  }

  function closeAuthModal() {
    $("authModal").classList.add("hidden");
  }

  async function handleAuthSubmit(e) {
    e.preventDefault();
    $("authError").classList.add("hidden");
    const username = $("authUsername").value.trim();
    const password = $("authPassword").value;
    const path = state.authMode === "register" ? "/api/auth/register" : "/api/auth/login";
    try {
      const res = await api(path, {
        method: "POST",
        body: JSON.stringify({ username, password })
      });
      state.authToken = res.token;
      state.currentUser = res.user;
      localStorage.setItem("chess_auth_token", res.token);
      renderAuthUi();
      closeAuthModal();
      showToast(t("signedInAs", { name: res.user.username }));
      if (state.mode === "leaderboard") loadLeaderboard();
    } catch (err) {
      $("authError").textContent = err.message || "Authentication failed.";
      $("authError").classList.remove("hidden");
    }
  }

  function logout() {
    state.authToken = null;
    state.currentUser = null;
    localStorage.removeItem("chess_auth_token");
    renderAuthUi();
    showToast(t("signedOut"));
    if (state.mode === "admin") showLobby();
  }

  async function showLeaderboard() {
    disconnectWs();
    stopClockTicker();
    cancelMatchmaking();
    hideAllViews();
    $("leaderboardView").classList.remove("hidden");
    setActiveModeTab("leaderboard");
    await loadLeaderboard();
  }

  async function loadLeaderboard() {
    $("lbByEloBtn").className = `btn btn-sm ${state.lbSort === "elo" ? "btn-primary" : "btn-secondary"}`;
    $("lbByPuzzleBtn").className = `btn btn-sm ${state.lbSort === "puzzle" ? "btn-primary" : "btn-secondary"}`;
    try {
      const rows = await api(`/api/leaderboard?by=${state.lbSort}&limit=50`);
      const tbody = $("leaderboardBody");
      tbody.innerHTML = "";
      rows.forEach((u, idx) => {
        const rankName = state.lang === "fa" ? u.rank.nameFa : u.rank.nameEn;
        const eloVal = state.lbSort === "puzzle" ? u.puzzleElo : u.gameElo;
        const tr = document.createElement("tr");
        tr.innerHTML = `
          <td>${idx + 1}</td>
          <td><strong>${escapeHtml(u.username)}</strong></td>
          <td><span class="role-chip role-${u.role.toLowerCase()}">${escapeHtml(translateRole(u.role))}</span></td>
          <td><span class="rank-badge" style="border-color:${u.rank.colorHex}80;color:${u.rank.colorHex}">${u.rank.icon} ${escapeHtml(rankName)}</span></td>
          <td dir="ltr"><strong>${eloVal}</strong></td>
          <td dir="ltr">${u.wins} / ${u.losses} / ${u.draws}</td>
        `;
        tbody.appendChild(tr);
      });
    } catch (err) {
      showToast(err.message);
    }
  }

  async function showAdmin() {
    disconnectWs();
    stopClockTicker();
    cancelMatchmaking();
    hideAllViews();
    $("adminView").classList.remove("hidden");
    setActiveModeTab("admin");
    await loadAdminUsers();
  }

  async function loadAdminUsers() {
    try {
      const users = await api("/api/admin/users");
      const isAdmin = state.currentUser?.role === "Admin";
      const tbody = $("adminUsersBody");
      tbody.innerHTML = "";
      for (const u of users) {
        const rankName = state.lang === "fa" ? u.rank.nameFa : u.rank.nameEn;
        const tr = document.createElement("tr");
        tr.innerHTML = `
          <td><strong>${escapeHtml(u.username)}</strong></td>
          <td>
            <select class="admin-role-select" data-uid="${u.id}" ${isAdmin ? "" : "disabled"}>
              <option value="Player" ${u.role === "Player" ? "selected" : ""}>${escapeHtml(translateRole("Player"))}</option>
              <option value="Moderator" ${u.role === "Moderator" ? "selected" : ""}>${escapeHtml(translateRole("Moderator"))}</option>
              <option value="Admin" ${u.role === "Admin" ? "selected" : ""}>${escapeHtml(translateRole("Admin"))}</option>
            </select>
          </td>
          <td><span class="rank-badge" style="border-color:${u.rank.colorHex}80;color:${u.rank.colorHex}">${u.rank.icon} ${escapeHtml(rankName)}</span></td>
          <td><input class="admin-elo-input" type="number" min="100" max="3500" value="${u.gameElo}" data-game-elo="${u.id}" ${isAdmin ? "" : "disabled"} /></td>
          <td><input class="admin-elo-input" type="number" min="100" max="3500" value="${u.puzzleElo}" data-puzzle-elo="${u.id}" ${isAdmin ? "" : "disabled"} /></td>
          <td>
            ${isAdmin ? `<button class="btn btn-primary btn-xs nowrap" data-save-uid="${u.id}">${escapeHtml(t("save"))}</button>` : "—"}
          </td>
        `;
        if (isAdmin) {
          tr.querySelector(`[data-save-uid="${u.id}"]`).addEventListener("click", async () => {
            const role = tr.querySelector(`[data-uid="${u.id}"]`).value;
            const gameElo = parseInt(tr.querySelector(`[data-game-elo="${u.id}"]`).value, 10);
            const puzzleElo = parseInt(tr.querySelector(`[data-puzzle-elo="${u.id}"]`).value, 10);
            try {
              await api(`/api/admin/users/${encodeURIComponent(u.id)}/role`, {
                method: "PUT",
                body: JSON.stringify({ role })
              });
              await api(`/api/admin/users/${encodeURIComponent(u.id)}/elo`, {
                method: "PUT",
                body: JSON.stringify({ gameElo, puzzleElo })
              });
              showToast(t("saved"));
              await restoreSession();
              await loadAdminUsers();
            } catch (err) {
              showToast(err.message);
            }
          });
        }
        tbody.appendChild(tr);
      }
    } catch (err) {
      showToast(err.message);
    }
  }

  // --- Server Info (used internally to hide dev hints in production) ---
  async function loadClusterStats() {
    try {
      const s = await api("/api/stats");
      state.lastClusterStats = s;
      $("authDevHint")?.classList.toggle("hidden", !s.isDev);
    } catch {
      state.lastClusterStats = null;
    }
  }

  async function loadPublicGames() {
    try {
      const games = await api("/api/games?limit=25");
      const container = $("publicGamesList");
      if (!games.length) {
        container.innerHTML = `<p class="muted">${escapeHtml(t("noActiveGames"))}</p>`;
        return;
      }
      container.innerHTML = "";
      for (const g of games) {
        const row = document.createElement("div");
        row.className = "game-row";
        const statusText = g.isWaitingForOpponent
          ? t("waitingOpponentShort")
          : (g.outcome === "Ongoing"
              ? t("liveMoves", { count: g.moveCount })
              : translateOutcome(g.outcome, g.outcome));

        row.innerHTML = `
          <div>
            <div class="game-row-title">${escapeHtml(g.whiteName)} vs ${escapeHtml(g.blackName)}</div>
            <div class="game-row-sub">${escapeHtml(g.timeControl)} · ${escapeHtml(statusText)}</div>
          </div>
          <button class="btn ${g.isWaitingForOpponent ? "btn-primary" : "btn-secondary"} btn-sm nowrap">
            ${escapeHtml(g.isWaitingForOpponent ? t("join") : t("watch"))}
          </button>
        `;
        row.querySelector("button").addEventListener("click", () => openGame(g.id, g.isWaitingForOpponent));
        container.appendChild(row);
      }
    } catch { /* ignore */ }
  }

  // --- Navigation ---
  function showLobby() {
    disconnectWs();
    stopClockTicker();
    cancelMatchmaking();
    state.gameId = null;
    state.game = null;
    state.selectedSquare = null;
    hideAllViews();
    $("lobbyView").classList.remove("hidden");
    setActiveModeTab("lobby");
    if (location.pathname !== "/") history.pushState({}, "", "/");
    loadPublicGames();
    loadClusterStats();
  }

  async function showRoadmap() {
    disconnectWs();
    stopClockTicker();
    cancelMatchmaking();
    hideAllViews();
    $("puzzleRoadmapView").classList.remove("hidden");
    setActiveModeTab("roadmap");

    try {
      const [roadmap, daily] = await Promise.all([
        api("/api/puzzles/roadmap"),
        api("/api/puzzles/daily")
      ]);
      state.roadmap = roadmap;
      state.dailyPuzzle = daily;
      renderRoadmap();
    } catch (err) {
      showToast(err.message);
    }
  }

  async function openDailyPuzzle() {
    disconnectWs();
    stopClockTicker();
    cancelMatchmaking();
    try {
      const daily = await api("/api/puzzles/daily");
      state.dailyPuzzle = daily;
      loadPuzzleIntoPlayer(daily, "daily");
    } catch (err) {
      showToast(err.message);
    }
  }

  async function openPuzzleById(id) {
    try {
      if (!state.roadmap.length) {
        state.roadmap = await api("/api/puzzles/roadmap");
      }
      const p = await api(`/api/puzzles/${encodeURIComponent(id)}`);
      loadPuzzleIntoPlayer(p, "roadmap");
    } catch (err) {
      showToast(err.message);
    }
  }

  function getDailyStateKey(dateUtc) {
    return `chess_daily_state_${dateUtc}`;
  }

  function loadDailyState(dateUtc) {
    try {
      return JSON.parse(localStorage.getItem(getDailyStateKey(dateUtc)) || "null") || { hearts: 3, status: "playing" };
    } catch {
      return { hearts: 3, status: "playing" };
    }
  }

  function saveDailyState(dateUtc, obj) {
    if (!dateUtc) return;
    localStorage.setItem(getDailyStateKey(dateUtc), JSON.stringify(obj));
  }

  function renderPuzzleHearts() {
    const el = $("puzzleHeartsBadge");
    if (!el || !state.puzzle) return;
    if (!state.puzzle.isDaily) {
      el.classList.add("hidden");
      return;
    }
    el.classList.remove("hidden");
    const filled = Math.max(0, Math.min(3, state.puzzleHearts));
    el.textContent = "❤️".repeat(filled) + "🖤".repeat(3 - filled);
  }

  async function revealLostDailySolution() {
    if (!state.puzzle) return;
    try {
      const sol = await api(`/api/puzzles/${encodeURIComponent(state.puzzle.id)}/solution`);
      state.puzzleFen = sol.finalFen;
      state.puzzleSideToMove = sol.sideToMove;
      state.puzzleInCheck = sol.inCheck;
      state.puzzleLastFrom = sol.lastFrom;
      state.puzzleLastTo = sol.lastTo;
      state.puzzleMovesSan = sol.sanLine || [];
      state.puzzleLegalMoves = {};
    } catch { /* ignore */ }

    state.puzzleFailed = true;
    state.puzzleSolved = true;
    if (state.puzzle.dateUtc) {
      saveDailyState(state.puzzle.dateUtc, { hearts: 0, status: "lost" });
      localStorage.setItem("chess_daily_streak", "0");
    }

    const banner = $("puzzleStatusBanner");
    banner.className = "status-banner wrong";
    banner.textContent = t("puzzleLostDaily");
    $("puzzleHintBtn").disabled = true;
    $("puzzleRetryBtn").disabled = true;
    $("puzzleNextBtn").classList.remove("hidden");
    $("puzzleStreakBadge").textContent = `🔥 0`;
    renderPuzzleHearts();
    renderPuzzleAll();
  }

  function loadPuzzleIntoPlayer(p, tabMode) {
    hideAllViews();
    $("puzzleView").classList.remove("hidden");
    setActiveModeTab(tabMode === "daily" ? "daily" : "roadmap");
    state.mode = "puzzle";

    state.puzzle = p;
    state.puzzleMoveIndex = 0;
    state.puzzleFen = p.fen;
    state.puzzleSideToMove = p.sideToMove;
    state.puzzleLegalMoves = p.legalMoves || {};
    state.puzzleLastFrom = null;
    state.puzzleLastTo = null;
    state.puzzleInCheck = false;
    state.puzzleSolved = false;
    state.puzzleFailed = false;
    state.puzzleMovesSan = [];
    state.puzzleFlipped = p.sideToMove === "black";
    state.puzzleSelectedSq = null;
    state.puzzleHintSq = null;
    state.puzzleBusy = false;
    state.puzzleHearts = 3;

    $("puzzleHintBtn").disabled = false;
    $("puzzleRetryBtn").disabled = false;

    const banner = $("puzzleStatusBanner");
    banner.className = "status-banner";
    banner.textContent = p.sideToMove === "white" ? t("findBestMoveWhite") : t("findBestMoveBlack");
    $("puzzleHintBox").classList.add("hidden");
    $("puzzleHintBox").textContent = "";
    $("puzzleNextBtn").classList.add("hidden");

    if (p.isDaily && p.dateUtc) {
      const ds = loadDailyState(p.dateUtc);
      state.puzzleHearts = typeof ds.hearts === "number" ? ds.hearts : 3;
      if (ds.status === "lost" || state.puzzleHearts <= 0) {
        revealLostDailySolution();
        return;
      }
    }

    renderPuzzleHearts();
    renderPuzzleAll();
  }

  function renderRoadmap() {
    const solved = getSolvedSet();
    const streak = getDailyStreak();
    $("dailyStreakBadge").textContent = `🔥 ${streak}`;

    if (state.dailyPuzzle) {
      const d = state.dailyPuzzle;
      $("dailyPuzzleTitle").textContent = state.lang === "fa" ? d.titleFa : d.titleEn;
      $("dailyEloBadge").textContent = `Elo ${d.rating}`;
      $("dailyPuzzleMeta").textContent = t("dailyMeta", { date: d.dateUtc || "", theme: d.theme });
    }

    const total = state.roadmap.reduce((acc, tier) => acc + tier.puzzles.length, 0);
    let maxSolvedRating = 400;
    let solvedCount = 0;

    // Collect distinct themes across all 240 puzzles for filter chips
    const themeCounts = new Map();
    for (const tier of state.roadmap) {
      for (const p of tier.puzzles) {
        if (solved.has(p.id)) {
          solvedCount++;
          if (p.rating > maxSolvedRating) maxSolvedRating = p.rating;
        }
        themeCounts.set(p.theme, (themeCounts.get(p.theme) || 0) + 1);
      }
    }

    // Render theme filter chips
    const chipsEl = $("themeFilterChips");
    chipsEl.innerHTML = "";
    const allChip = document.createElement("button");
    allChip.className = `filter-chip ${state.puzzleThemeFilter === "all" ? "active" : ""}`;
    allChip.textContent = `${t("allThemes")} (${total})`;
    allChip.addEventListener("click", () => {
      Sound.click();
      state.puzzleThemeFilter = "all";
      renderRoadmap();
    });
    chipsEl.appendChild(allChip);

    for (const [theme, count] of [...themeCounts.entries()].sort((a, b) => b[1] - a[1])) {
      const chip = document.createElement("button");
      chip.className = `filter-chip ${state.puzzleThemeFilter === theme ? "active" : ""}`;
      chip.textContent = `${theme} (${count})`;
      chip.addEventListener("click", () => {
        Sound.click();
        state.puzzleThemeFilter = theme;
        renderRoadmap();
      });
      chipsEl.appendChild(chip);
    }

    const grid = $("roadmapTiersGrid");
    grid.innerHTML = "";

    for (const tier of state.roadmap) {
      const tierSolved = tier.puzzles.filter((p) => solved.has(p.id)).length;
      const filtered = tier.puzzles.filter((p) => {
        if (state.puzzleThemeFilter !== "all" && p.theme !== state.puzzleThemeFilter) return false;
        if (state.puzzleHideSolved && solved.has(p.id)) return false;
        return true;
      });

      const isExpanded = state.expandedTiers.has(tier.id) || state.puzzleThemeFilter !== "all";
      const visible = isExpanded ? filtered : filtered.slice(0, 8);

      const card = document.createElement("div");
      card.className = `tier-card ${tierSolved === tier.puzzles.length && tier.puzzles.length > 0 ? "tier-complete" : ""}`;
      const tierName = state.lang === "fa" ? tier.nameFa : tier.nameEn;
      const tierDesc = state.lang === "fa" ? tier.descriptionFa : tier.descriptionEn;
      const pct = tier.puzzles.length ? Math.round((tierSolved / tier.puzzles.length) * 100) : 0;

      card.innerHTML = `
        <div class="tier-head">
          <div>
            <div class="tier-title">${escapeHtml(tierName)}</div>
            <div class="tier-desc">${escapeHtml(tierDesc)} · ${tierSolved}/${tier.puzzles.length}</div>
          </div>
          <span class="elo-pill">${tier.minElo}–${tier.maxElo}</span>
        </div>
        <div class="progress-track">
          <div class="progress-fill" style="width:${pct}%"></div>
        </div>
        <div class="tier-puzzles"></div>
      `;

      const listEl = card.querySelector(".tier-puzzles");
      if (!visible.length) {
        const empty = document.createElement("div");
        empty.className = "muted";
        empty.style.gridColumn = "1 / -1";
        empty.style.fontSize = "0.82rem";
        empty.textContent = t("noFilterMatches");
        listEl.appendChild(empty);
      } else {
        for (const p of visible) {
          const isDone = solved.has(p.id);
          const btn = document.createElement("button");
          btn.className = `puzzle-chip ${isDone ? "solved" : ""}`;
          btn.innerHTML = `
            <div>
              <div class="puzzle-chip-title">${escapeHtml(state.lang === "fa" ? p.titleFa : p.titleEn)}</div>
              <div class="puzzle-chip-meta">Elo ${p.rating} · ${escapeHtml(p.theme)}</div>
            </div>
            <span class="puzzle-check">${isDone ? "✓" : ""}</span>
          `;
          btn.addEventListener("click", () => openPuzzleById(p.id));
          listEl.appendChild(btn);
        }
      }

      if (filtered.length > 8 && state.puzzleThemeFilter === "all") {
        const toggleBtn = document.createElement("button");
        toggleBtn.className = "btn btn-ghost btn-xs tier-expand-btn";
        toggleBtn.textContent = isExpanded ? t("showLess") : t("showAllCount", { count: filtered.length });
        toggleBtn.addEventListener("click", () => {
          Sound.click();
          if (state.expandedTiers.has(tier.id)) state.expandedTiers.delete(tier.id);
          else state.expandedTiers.add(tier.id);
          renderRoadmap();
        });
        card.appendChild(toggleBtn);
      }

      grid.appendChild(card);
    }

    $("roadmapSolvedCount").textContent = `${solvedCount} / ${total}`;
    $("estimatedEloValue").textContent = String(maxSolvedRating);
    $("roadmapProgressFill").style.width = total ? `${Math.round((solvedCount / total) * 100)}%` : "0%";
  }

  function renderPuzzleAll() {
    const p = state.puzzle;
    if (!p) return;

    $("puzzleTitleText").textContent = state.lang === "fa" ? p.titleFa : p.titleEn;
    $("puzzleRatingBadge").textContent = `Elo ${p.rating}`;
    $("puzzleThemeBadge").textContent = p.theme;
    $("puzzleDailyTag").classList.toggle("hidden", !p.isDaily);
    $("puzzleStreakBadge").textContent = `🔥 ${getDailyStreak()}`;

    const tierObj = state.roadmap.find((tr) => tr.id === p.tierId);
    $("puzzleTierBadge").textContent = tierObj
      ? `${state.lang === "fa" ? tierObj.nameFa : tierObj.nameEn} (${tierObj.minElo}–${tierObj.maxElo})`
      : p.tierId;

    renderPuzzleBoard();
    renderPuzzleMoves();
  }

  function renderPuzzleBoard() {
    const boardEl = $("puzzleBoard");
    boardEl.innerHTML = "";
    const pieces = parseFenBoard(state.puzzleFen);
    const legalTargets = state.puzzleSelectedSq ? (state.puzzleLegalMoves[state.puzzleSelectedSq] || []) : [];

    let checkedKingSq = null;
    if (state.puzzleInCheck) {
      const targetKingChar = state.puzzleSideToMove === "white" ? "K" : "k";
      for (const [sq, ch] of Object.entries(pieces)) {
        if (ch === targetKingChar) { checkedKingSq = sq; break; }
      }
    }

    for (let row = 0; row < 8; row++) {
      for (let col = 0; col < 8; col++) {
        const rank = state.puzzleFlipped ? row + 1 : 8 - row;
        const file = state.puzzleFlipped ? 7 - col : col;
        const sq = String.fromCharCode(97 + file) + rank;
        const isLight = (file + rank) % 2 === 1;

        const sqEl = document.createElement("div");
        sqEl.className = `square ${isLight ? "light" : "dark"}`;
        if (sq === state.puzzleLastFrom || sq === state.puzzleLastTo) sqEl.classList.add("last-move");
        if (sq === state.puzzleLastTo) sqEl.classList.add("last-move-dest");
        if (sq === state.puzzleSelectedSq) sqEl.classList.add("selected");
        if (sq === state.puzzleHintSq) sqEl.classList.add("hint-sq");
        if (sq === checkedKingSq) sqEl.classList.add("in-check");

        if (col === 0) {
          const rLbl = document.createElement("span");
          rLbl.className = "coord-rank";
          rLbl.textContent = String(rank);
          sqEl.appendChild(rLbl);
        }
        if (row === 7) {
          const fLbl = document.createElement("span");
          fLbl.className = "coord-file";
          fLbl.textContent = String.fromCharCode(97 + file);
          sqEl.appendChild(fLbl);
        }

        const pc = pieces[sq];
        if (pc) {
          if (canControlPuzzlePiece(pc)) sqEl.classList.add("controllable");
          sqEl.insertAdjacentHTML("beforeend", pieceSvg(pc));
          const svg = sqEl.querySelector("svg");
          svg.addEventListener("dragstart", (e) => {
            if (!canControlPuzzlePiece(pc)) { e.preventDefault(); return; }
            state.puzzleSelectedSq = sq;
            e.dataTransfer.setData("text/plain", sq);
          });
        }

        if (legalTargets.includes(sq)) {
          const hint = document.createElement("div");
          hint.className = pc ? "legal-ring" : "legal-dot";
          sqEl.appendChild(hint);
        }

        sqEl.addEventListener("click", () => onPuzzleSquareClick(sq, pc));
        sqEl.addEventListener("dragover", (e) => { e.preventDefault(); sqEl.classList.add("drag-over"); });
        sqEl.addEventListener("dragleave", () => sqEl.classList.remove("drag-over"));
        sqEl.addEventListener("drop", (e) => {
          e.preventDefault();
          sqEl.classList.remove("drag-over");
          const from = e.dataTransfer.getData("text/plain");
          if (from && from !== sq) attemptPuzzleMove(from, sq);
        });

        boardEl.appendChild(sqEl);
      }
    }
  }

  function canControlPuzzlePiece(pieceChar) {
    if (!state.puzzle || state.puzzleSolved || state.puzzleBusy) return false;
    const isWhite = pieceChar === pieceChar.toUpperCase();
    return (isWhite && state.puzzleSideToMove === "white") || (!isWhite && state.puzzleSideToMove === "black");
  }

  function onPuzzleSquareClick(sq, pieceChar) {
    if (!state.puzzle || state.puzzleSolved || state.puzzleBusy) return;
    if (state.puzzleSelectedSq) {
      const targets = state.puzzleLegalMoves[state.puzzleSelectedSq] || [];
      if (targets.includes(sq)) {
        attemptPuzzleMove(state.puzzleSelectedSq, sq);
        return;
      }
    }
    if (pieceChar && canControlPuzzlePiece(pieceChar) && (state.puzzleLegalMoves[sq] || []).length > 0) {
      state.puzzleSelectedSq = state.puzzleSelectedSq === sq ? null : sq;
    } else {
      state.puzzleSelectedSq = null;
    }
    renderPuzzleBoard();
  }

  function attemptPuzzleMove(from, to) {
    const targets = state.puzzleLegalMoves[from] || [];
    if (!targets.includes(to)) {
      state.puzzleSelectedSq = null;
      renderPuzzleBoard();
      return;
    }

    const pieces = parseFenBoard(state.puzzleFen);
    const movingPiece = pieces[from];
    const destRank = to[1];
    const isPromotion = movingPiece && movingPiece.toLowerCase() === "p" && (destRank === "8" || destRank === "1");
    if (isPromotion) {
      state.promoContext = "puzzle";
      openPromotionModal(from, to, state.puzzleSideToMove === "white");
      return;
    }
    submitPuzzleMove(from, to, null);
  }

  async function submitPuzzleMove(from, to, promotion) {
    if (!state.puzzle || state.puzzleBusy) return;
    state.puzzleBusy = true;
    state.puzzleSelectedSq = null;

    try {
      const res = await api(`/api/puzzles/${encodeURIComponent(state.puzzle.id)}/move`, {
        method: "POST",
        body: JSON.stringify({
          moveIndex: state.puzzleMoveIndex,
          from,
          to,
          promotion
        })
      });

      const banner = $("puzzleStatusBanner");
      if (!res.correct) {
        Sound.wrong();
        triggerShake("puzzleBoard");

        if (state.puzzle.isDaily) {
          state.puzzleHearts = Math.max(0, state.puzzleHearts - 1);
          const hp = $("puzzleHeartsBadge");
          hp.classList.remove("pulse");
          void hp.offsetWidth;
          hp.classList.add("pulse");
          renderPuzzleHearts();

          if (state.puzzleHearts <= 0) {
            await revealLostDailySolution();
            return;
          }

          if (state.puzzle.dateUtc) {
            saveDailyState(state.puzzle.dateUtc, { hearts: state.puzzleHearts, status: "playing" });
          }
          banner.className = "status-banner wrong";
          banner.textContent = t("puzzleWrongHearts", { left: state.puzzleHearts });
          renderPuzzleBoard();
          return;
        }

        banner.className = "status-banner wrong";
        banner.textContent = t("puzzleWrong");
        renderPuzzleBoard();
        return;
      }

      state.puzzleHintSq = null;
      $("puzzleHintBox").classList.add("hidden");
      state.puzzleMoveIndex = res.nextMoveIndex;
      state.puzzleFen = res.fen;
      state.puzzleSideToMove = res.sideToMove;
      state.puzzleLegalMoves = res.legalMoves || {};
      state.puzzleInCheck = res.inCheck;
      state.puzzleLastFrom = res.replyFrom || res.playedFrom;
      state.puzzleLastTo = res.replyTo || res.playedTo;

      if (res.playedSan) state.puzzleMovesSan.push(res.playedSan);
      if (res.replySan) state.puzzleMovesSan.push(res.replySan);

      if (res.solved) {
        state.puzzleSolved = true;
        markPuzzleSolved(state.puzzle.id, state.puzzle.isDaily, state.puzzle.dateUtc);
        if (state.puzzle.isDaily && state.puzzle.dateUtc) {
          saveDailyState(state.puzzle.dateUtc, { hearts: state.puzzleHearts, status: "won" });
        }
        banner.className = "status-banner correct";
        banner.textContent = state.puzzle.isDaily ? t("puzzleSolvedDaily") : t("puzzleSolved");
        $("puzzleNextBtn").classList.remove("hidden");
        $("puzzleStreakBadge").textContent = `🔥 ${getDailyStreak()}`;
        Sound.solved();
        launchConfetti();
        if (state.authToken) restoreSession();
      } else {
        banner.className = "status-banner correct";
        banner.textContent = t("puzzleCorrect");
        if (res.inCheck) Sound.check();
        else if (res.playedSan?.includes("x")) Sound.capture();
        else Sound.move();
      }

      renderPuzzleAll();
    } catch (err) {
      showToast(err.message);
    } finally {
      state.puzzleBusy = false;
    }
  }

  function renderPuzzleMoves() {
    const list = $("puzzleMoveList");
    const moves = state.puzzleMovesSan;
    if (!moves.length) {
      list.innerHTML = `<div class="muted" dir="${state.lang === "fa" ? "rtl" : "ltr"}" style="padding:8px;text-align:center;">${escapeHtml(t("noMovesYet"))}</div>`;
      return;
    }
    let html = "";
    for (let i = 0; i < moves.length; i += 2) {
      const num = Math.floor(i / 2) + 1;
      html += `<div class="move-pair"><span class="move-num">${num}.</span><span>${escapeHtml(moves[i] || "")}</span><span>${escapeHtml(moves[i + 1] || "")}</span></div>`;
    }
    list.innerHTML = html;
    list.scrollTop = list.scrollHeight;
  }

  async function requestPuzzleHint() {
    if (!state.puzzle || state.puzzleSolved) return;
    try {
      const hint = await api(`/api/puzzles/${encodeURIComponent(state.puzzle.id)}/hint?moveIndex=${state.puzzleMoveIndex}`);
      state.puzzleHintSq = hint.fromSquare;
      const box = $("puzzleHintBox");
      box.textContent = state.lang === "fa" ? hint.hintFa : hint.hintEn;
      box.classList.remove("hidden");
      renderPuzzleBoard();
    } catch (err) {
      showToast(err.message);
    }
  }

  function openNextRoadmapPuzzle() {
    if (!state.roadmap.length || !state.puzzle) {
      showRoadmap();
      return;
    }
    const flat = state.roadmap.flatMap((tr) => tr.puzzles);
    const idx = flat.findIndex((p) => p.id === state.puzzle.id);
    const next = flat[(idx + 1) % flat.length];
    if (next) openPuzzleById(next.id);
  }

  // --- Multiplayer Game Navigation ---
  async function openGame(gameId, autoJoin = false) {
    cancelMatchmaking();
    state.gameId = gameId.trim().toLowerCase();
    state.playerToken = getSavedToken(state.gameId);
    state.selectedSquare = null;
    state.flagRequestedForVersion = -1;

    if (location.pathname !== `/game/${state.gameId}`) {
      history.pushState({}, "", `/game/${state.gameId}`);
    }

    hideAllViews();
    $("gameView").classList.remove("hidden");
    setActiveModeTab("lobby");
    state.mode = "game";
    $("gameIdDisplay").textContent = state.gameId;

    try {
      const snap = await api(`/api/games/${state.gameId}`);
      applySnapshot(snap, true);

      if (autoJoin && snap.isWaitingForOpponent && snap.yourColor === "spectator") {
        await joinCurrentGame();
      }
      connectWs();
    } catch (err) {
      showToast(err.message);
      showLobby();
    }
  }

  async function joinCurrentGame() {
    try {
      const res = await api(`/api/games/${state.gameId}/join`, {
        method: "POST",
        body: JSON.stringify({ playerName: getPlayerName() })
      });
      state.playerToken = res.playerToken;
      state.myColor = res.color;
      saveToken(res.gameId, res.playerToken, res.color);
      applySnapshot(res.snapshot, true);
      connectWs();
      const colorLabel = res.color === "white" ? t("colorWhite") : t("colorBlack");
      showToast(t("joinedAs", { color: colorLabel }));
    } catch (err) {
      showToast(err.message);
    }
  }

  // --- WebSocket Real-Time Connection ---
  function disconnectWs() {
    clearTimeout(state.wsReconnectTimer);
    if (state.ws) {
      try { state.ws.close(); } catch { }
      state.ws = null;
    }
    setWsDot("offline");
  }

  function setWsDot(status) {
    state.lastWsStatus = status;
    const dot = $("wsStatusDot");
    dot.className = "ws-dot " + (status === "connected" ? "connected" : status === "offline" ? "offline" : "");
    dot.title = t("wsTitle", { status });
  }

  function connectWs() {
    disconnectWs();
    if (!state.gameId) return;

    const proto = location.protocol === "https:" ? "wss:" : "ws:";
    const tokenQ = state.playerToken ? `?token=${encodeURIComponent(state.playerToken)}` : "";
    const url = `${proto}//${location.host}/ws/games/${encodeURIComponent(state.gameId)}${tokenQ}`;

    const ws = new WebSocket(url);
    state.ws = ws;

    ws.onopen = () => {
      setWsDot("connected");
      loadClusterStats();
    };

    ws.onmessage = (ev) => {
      try {
        const msg = JSON.parse(ev.data);
        if (msg.type === "state" && msg.game) {
          applySnapshot(msg.game, false);
        } else if (msg.type === "error" && msg.error) {
          showToast(msg.error);
        }
      } catch { }
    };

    ws.onclose = () => {
      if (state.ws !== ws) return;
      setWsDot("offline");
      if (state.gameId) {
        state.wsReconnectTimer = setTimeout(connectWs, 1800);
      }
    };
  }

  // --- State Application & Rendering ---
  function applySnapshot(snap, initialOrientation) {
    if (snap.yourColor && snap.yourColor !== "spectator") {
      state.myColor = snap.yourColor;
    } else if (state.playerToken) {
      const savedColor = localStorage.getItem(`chess_color_${snap.id}`);
      if (savedColor) state.myColor = savedColor;
    } else {
      state.myColor = "spectator";
    }

    if (initialOrientation) {
      state.flipped = state.myColor === "black";
      state.lastGameMoveCount = (snap.moves || []).length;
      state.lastGameFinished = !!snap.isFinished;
    } else {
      const nextCount = (snap.moves || []).length;
      if (nextCount > state.lastGameMoveCount) {
        const lastMove = snap.moves[nextCount - 1];
        const san = lastMove?.san || "";
        if (snap.isFinished) {
          Sound.solved();
          if (snap.winner && snap.winner === state.myColor) launchConfetti();
        } else if (snap.inCheck) {
          Sound.check();
        } else if (san.startsWith("O-O")) {
          Sound.castle();
        } else if (san.includes("x")) {
          Sound.capture();
        } else {
          Sound.move();
        }
      } else if (snap.isFinished && !state.lastGameFinished) {
        Sound.solved();
        if (snap.winner && snap.winner === state.myColor) launchConfetti();
      }
      state.lastGameMoveCount = nextCount;
      state.lastGameFinished = !!snap.isFinished;
    }

    state.game = snap;
    state.lastSyncPerfMs = performance.now();
    state.selectedSquare = null;

    renderAll();
    startClockTicker();
  }

  function parseFenBoard(fen) {
    const placement = fen.split(" ")[0];
    const rows = placement.split("/");
    const map = {};
    for (let r = 0; r < 8; r++) {
      const rank = 8 - r;
      let file = 0;
      for (const ch of rows[r]) {
        if (ch >= "1" && ch <= "8") {
          file += parseInt(ch, 10);
        } else {
          const sq = String.fromCharCode(97 + file) + rank;
          map[sq] = ch;
          file++;
        }
      }
    }
    return map;
  }

  function renderAll() {
    const g = state.game;
    if (!g) return;

    $("gameIdDisplay").textContent = g.id;

    const roleText = state.myColor === "spectator"
      ? t("spectating")
      : (state.myColor === "white" ? t("playingAsWhite") : t("playingAsBlack"));
    $("roleBadge").textContent = roleText;

    const banner = $("statusBanner");
    banner.classList.toggle("finished", g.isFinished);
    if (g.isFinished) {
      banner.textContent = translateOutcome(g.outcome, g.outcomeDescription);
    } else if (g.isWaitingForOpponent) {
      banner.textContent = t("waitingForOpponent");
    } else {
      const turnLabel = g.sideToMove === "white" ? t("whiteToMove") : t("blackToMove");
      banner.textContent = g.inCheck ? `${turnLabel}${t("checkSuffix")}` : turnLabel;
    }

    $("joinSeatBox").classList.toggle("hidden", !(g.isWaitingForOpponent && state.myColor === "spectator"));
    $("inviteBox").classList.toggle("hidden", !(g.isWaitingForOpponent && state.myColor !== "spectator"));
    $("inviteLinkInput").value = `${location.origin}/game/${g.id}`;

    const showIncomingDraw = !g.isFinished && g.drawOfferBy && state.myColor !== "spectator" && g.drawOfferBy !== state.myColor;
    $("drawOfferBox").classList.toggle("hidden", !showIncomingDraw);

    const isActivePlayer = !g.isFinished && !g.isWaitingForOpponent && state.myColor !== "spectator";
    $("resignBtn").disabled = !isActivePlayer;
    $("offerDrawBtn").disabled = !isActivePlayer || g.isBotGame;
    $("offerDrawBtn").textContent = g.drawOfferBy === state.myColor ? t("drawOffered") : t("offerDraw");

    const topIsWhite = state.flipped;
    $("topPlayerName").textContent = topIsWhite ? g.whiteName : g.blackName;
    $("bottomPlayerName").textContent = topIsWhite ? g.blackName : g.whiteName;
    $("topColorDot").className = `color-dot ${topIsWhite ? "white" : "black"}`;
    $("bottomColorDot").className = `color-dot ${topIsWhite ? "black" : "white"}`;

    const topTurn = !g.isFinished && !g.isWaitingForOpponent && g.sideToMove === (topIsWhite ? "white" : "black");
    const bottomTurn = !g.isFinished && !g.isWaitingForOpponent && g.sideToMove === (topIsWhite ? "black" : "white");
    $("topPlayerBar").classList.toggle("active-turn", topTurn);
    $("bottomPlayerBar").classList.toggle("active-turn", bottomTurn);
    $("topTurnTag").classList.toggle("hidden", !topTurn);
    $("bottomTurnTag").classList.toggle("hidden", !bottomTurn);

    renderClocks();
    renderBoard();
    renderMoves();
  }

  function renderBoard() {
    const g = state.game;
    const boardEl = $("chessBoard");
    boardEl.innerHTML = "";
    const pieces = parseFenBoard(g.fen);
    const legalTargets = state.selectedSquare ? (g.legalMoves[state.selectedSquare] || []) : [];

    let checkedKingSq = null;
    if (g.inCheck) {
      const targetKingChar = g.sideToMove === "white" ? "K" : "k";
      for (const [sq, ch] of Object.entries(pieces)) {
        if (ch === targetKingChar) { checkedKingSq = sq; break; }
      }
    }

    for (let row = 0; row < 8; row++) {
      for (let col = 0; col < 8; col++) {
        const rank = state.flipped ? row + 1 : 8 - row;
        const file = state.flipped ? 7 - col : col;
        const sq = String.fromCharCode(97 + file) + rank;
        const isLight = (file + rank) % 2 === 1;

        const sqEl = document.createElement("div");
        sqEl.className = `square ${isLight ? "light" : "dark"}`;
        sqEl.dataset.sq = sq;

        if (sq === g.lastMoveFrom || sq === g.lastMoveTo) sqEl.classList.add("last-move");
        if (sq === g.lastMoveTo) sqEl.classList.add("last-move-dest");
        if (sq === state.selectedSquare) sqEl.classList.add("selected");
        if (sq === checkedKingSq) sqEl.classList.add("in-check");

        if (col === 0) {
          const rLbl = document.createElement("span");
          rLbl.className = "coord-rank";
          rLbl.textContent = String(rank);
          sqEl.appendChild(rLbl);
        }
        if (row === 7) {
          const fLbl = document.createElement("span");
          fLbl.className = "coord-file";
          fLbl.textContent = String.fromCharCode(97 + file);
          sqEl.appendChild(fLbl);
        }

        const p = pieces[sq];
        if (p) {
          if (canControlSquare(sq, p)) sqEl.classList.add("controllable");
          sqEl.insertAdjacentHTML("beforeend", pieceSvg(p));
          const svg = sqEl.querySelector("svg");
          svg.addEventListener("dragstart", (e) => {
            if (!canControlSquare(sq, p)) { e.preventDefault(); return; }
            state.selectedSquare = sq;
            e.dataTransfer.setData("text/plain", sq);
          });
        }

        if (legalTargets.includes(sq)) {
          const hint = document.createElement("div");
          hint.className = p ? "legal-ring" : "legal-dot";
          sqEl.appendChild(hint);
        }

        sqEl.addEventListener("click", () => onSquareClick(sq, p));
        sqEl.addEventListener("dragover", (e) => { e.preventDefault(); sqEl.classList.add("drag-over"); });
        sqEl.addEventListener("dragleave", () => sqEl.classList.remove("drag-over"));
        sqEl.addEventListener("drop", (e) => {
          e.preventDefault();
          sqEl.classList.remove("drag-over");
          const from = e.dataTransfer.getData("text/plain");
          if (from && from !== sq) attemptMove(from, sq);
        });

        boardEl.appendChild(sqEl);
      }
    }
  }

  function canControlSquare(sq, pieceChar) {
    const g = state.game;
    if (!g || g.isFinished || g.isWaitingForOpponent) return false;
    if (state.myColor !== g.sideToMove) return false;
    const isWhitePiece = pieceChar === pieceChar.toUpperCase();
    return (isWhitePiece && state.myColor === "white") || (!isWhitePiece && state.myColor === "black");
  }

  function onSquareClick(sq, pieceChar) {
    const g = state.game;
    if (!g || g.isFinished || g.isWaitingForOpponent) return;

    if (state.selectedSquare) {
      const targets = g.legalMoves[state.selectedSquare] || [];
      if (targets.includes(sq)) {
        attemptMove(state.selectedSquare, sq);
        return;
      }
    }

    if (pieceChar && canControlSquare(sq, pieceChar) && (g.legalMoves[sq] || []).length > 0) {
      state.selectedSquare = state.selectedSquare === sq ? null : sq;
    } else {
      state.selectedSquare = null;
    }
    renderBoard();
  }

  function attemptMove(from, to) {
    const g = state.game;
    const targets = g.legalMoves[from] || [];
    if (!targets.includes(to)) {
      state.selectedSquare = null;
      renderBoard();
      return;
    }

    const pieces = parseFenBoard(g.fen);
    const movingPiece = pieces[from];
    const destRank = to[1];
    const isPromotion = movingPiece && movingPiece.toLowerCase() === "p" && (destRank === "8" || destRank === "1");

    if (isPromotion) {
      state.promoContext = "game";
      openPromotionModal(from, to, state.myColor === "white");
      return;
    }

    submitMove(from, to, null);
  }

  function openPromotionModal(from, to, isWhite) {
    state.pendingPromo = { from, to };
    const choices = $("promoChoices");
    choices.innerHTML = "";
    const pieces = isWhite ? ["Q", "R", "B", "N"] : ["q", "r", "b", "n"];
    const names = ["queen", "rook", "bishop", "knight"];

    pieces.forEach((ch, idx) => {
      const btn = document.createElement("button");
      btn.className = "promo-btn";
      btn.innerHTML = pieceSvg(ch);
      btn.addEventListener("click", () => {
        $("promoModal").classList.add("hidden");
        const p = state.pendingPromo;
        state.pendingPromo = null;
        if (!p) return;
        if (state.promoContext === "puzzle") submitPuzzleMove(p.from, p.to, names[idx]);
        else submitMove(p.from, p.to, names[idx]);
      });
      choices.appendChild(btn);
    });

    $("promoModal").classList.remove("hidden");
  }

  async function submitMove(from, to, promotion) {
    state.selectedSquare = null;
    if (state.ws && state.ws.readyState === WebSocket.OPEN) {
      state.ws.send(JSON.stringify({ type: "move", from, to, promotion }));
      return;
    }
    try {
      const snap = await api(`/api/games/${state.gameId}/moves`, {
        method: "POST",
        body: JSON.stringify({ from, to, promotion })
      });
      applySnapshot(snap, false);
    } catch (err) {
      showToast(err.message);
      renderBoard();
    }
  }

  function renderMoves() {
    const list = $("moveList");
    const moves = state.game.moves || [];
    if (!moves.length) {
      list.innerHTML = `<div class="muted" dir="${state.lang === "fa" ? "rtl" : "ltr"}" style="padding:8px;text-align:center;">${escapeHtml(t("noMovesYet"))}</div>`;
      return;
    }
    let html = "";
    for (let i = 0; i < moves.length; i += 2) {
      const num = Math.floor(i / 2) + 1;
      const w = moves[i]?.san || "";
      const b = moves[i + 1]?.san || "";
      html += `<div class="move-pair"><span class="move-num">${num}.</span><span>${escapeHtml(w)}</span><span>${escapeHtml(b)}</span></div>`;
    }
    list.innerHTML = html;
    list.scrollTop = list.scrollHeight;
  }

  // --- Live Clocks ---
  function formatMs(ms) {
    const clamped = Math.max(0, Math.ceil(ms / 1000));
    const m = Math.floor(clamped / 60);
    const s = clamped % 60;
    return `${String(m).padStart(2, "0")}:${String(s).padStart(2, "0")}`;
  }

  function renderClocks() {
    const g = state.game;
    if (!g) return;
    let wMs = g.whiteTimeMs;
    let bMs = g.blackTimeMs;

    if (g.clockRunning && !g.isFinished) {
      const elapsed = performance.now() - state.lastSyncPerfMs;
      if (g.sideToMove === "white") wMs = Math.max(0, wMs - elapsed);
      else bMs = Math.max(0, bMs - elapsed);

      if ((wMs === 0 || bMs === 0) && state.flagRequestedForVersion !== g.version) {
        state.flagRequestedForVersion = g.version;
        api(`/api/games/${g.id}/flag`, { method: "POST" }).then((s) => applySnapshot(s, false)).catch(() => {});
      }
    }

    const topIsWhite = state.flipped;
    const topMs = topIsWhite ? wMs : bMs;
    const bottomMs = topIsWhite ? bMs : wMs;

    $("topClock").textContent = formatMs(topMs);
    $("bottomClock").textContent = formatMs(bottomMs);
    $("topClock").classList.toggle("low-time", topMs < 20_000 && !g.isFinished);
    $("bottomClock").classList.toggle("low-time", bottomMs < 20_000 && !g.isFinished);
  }

  function startClockTicker() {
    stopClockTicker();
    state.clockTimer = setInterval(renderClocks, 200);
  }

  function stopClockTicker() {
    clearInterval(state.clockTimer);
    state.clockTimer = null;
  }

  // --- Matchmaking ---
  function cancelMatchmaking() {
    clearInterval(state.matchPollTimer);
    state.matchPollTimer = null;
    $("matchmakingBanner").classList.add("hidden");
  }

  async function startQuickMatch() {
    cancelMatchmaking();
    try {
      const res = await api("/api/matchmaking/join", {
        method: "POST",
        body: JSON.stringify({
          playerName: getPlayerName(),
          timeSeconds: state.selectedTime,
          incrementSeconds: state.selectedInc
        })
      });

      if (res.status === "matched") {
        saveToken(res.gameId, res.playerToken, res.color);
        openGame(res.gameId);
        return;
      }

      $("matchmakingBanner").classList.remove("hidden");
      $("matchmakingText").textContent = t("waitingInQueue", { tc: `${state.selectedTime / 60}+${state.selectedInc}` });

      state.matchPollTimer = setInterval(async () => {
        try {
          const poll = await api(`/api/matchmaking/${res.ticketId}`);
          if (poll.status === "matched") {
            cancelMatchmaking();
            saveToken(poll.gameId, poll.playerToken, poll.color);
            openGame(poll.gameId);
          }
        } catch {
          cancelMatchmaking();
        }
      }, 1000);
    } catch (err) {
      showToast(err.message);
    }
  }

  async function createNewGame(vsBot) {
    try {
      const res = await api("/api/games", {
        method: "POST",
        body: JSON.stringify({
          playerName: getPlayerName(),
          preferredColor: $("colorSelect").value,
          timeSeconds: state.selectedTime,
          incrementSeconds: state.selectedInc,
          isPublic: !vsBot,
          vsBot,
          botDifficulty: parseInt($("botLevelSelect").value, 10)
        })
      });
      saveToken(res.gameId, res.playerToken, res.color);
      openGame(res.gameId);
    } catch (err) {
      showToast(err.message);
    }
  }

  // --- Wire UI Events ---
  function init() {
    $("playerNameInput").value = localStorage.getItem("chess_player_name") || "";

    applySkin(state.skin, false);
    applyLanguage(state.lang);
    renderSoundButton();

    $("soundToggleBtn").addEventListener("click", () => {
      state.soundEnabled = !state.soundEnabled;
      localStorage.setItem("chess_sound", state.soundEnabled ? "on" : "off");
      renderSoundButton();
      if (state.soundEnabled) Sound.click();
      showToast(state.soundEnabled ? t("soundOn") : t("soundOff"));
    });

    $("langToggleBtn").addEventListener("click", () => {
      Sound.click();
      applyLanguage(state.lang === "en" ? "fa" : "en");
    });

    $("skinPicker").addEventListener("click", (e) => {
      const btn = e.target.closest(".skin-swatch");
      if (!btn) return;
      Sound.click();
      applySkin(btn.dataset.skin, true);
    });

    $("tabLobby").addEventListener("click", showLobby);
    $("tabDaily").addEventListener("click", openDailyPuzzle);
    $("tabRoadmap").addEventListener("click", showRoadmap);
    $("tabLeaderboard").addEventListener("click", showLeaderboard);
    $("tabAdmin").addEventListener("click", showAdmin);
    $("lbByEloBtn").addEventListener("click", () => { state.lbSort = "elo"; loadLeaderboard(); });
    $("lbByPuzzleBtn").addEventListener("click", () => { state.lbSort = "puzzle"; loadLeaderboard(); });
    $("adminRefreshBtn").addEventListener("click", loadAdminUsers);

    $("openAuthBtn").addEventListener("click", () => openAuthModal("login"));
    $("closeAuthModalBtn").addEventListener("click", closeAuthModal);
    $("authTabLogin").addEventListener("click", () => openAuthModal("login"));
    $("authTabRegister").addEventListener("click", () => openAuthModal("register"));
    $("authForm").addEventListener("submit", handleAuthSubmit);
    $("logoutBtn").addEventListener("click", logout);

    restoreSession();
    $("solveDailyBtn").addEventListener("click", openDailyPuzzle);
    $("backToRoadmapBtn").addEventListener("click", showRoadmap);
    $("puzzleHintBtn").addEventListener("click", requestPuzzleHint);
    $("puzzleRetryBtn").addEventListener("click", () => {
      if (state.puzzle) loadPuzzleIntoPlayer(state.puzzle, state.puzzle.isDaily ? "daily" : "roadmap");
    });
    $("puzzleFlipBtn").addEventListener("click", () => {
      state.puzzleFlipped = !state.puzzleFlipped;
      renderPuzzleBoard();
    });
    $("puzzleNextBtn").addEventListener("click", openNextRoadmapPuzzle);
    $("hideSolvedChk").addEventListener("change", (e) => {
      state.puzzleHideSolved = !!e.target.checked;
      renderRoadmap();
    });
    $("randomPuzzleBtn").addEventListener("click", () => {
      Sound.click();
      const solved = getSolvedSet();
      const pool = state.roadmap
        .flatMap((tr) => tr.puzzles)
        .filter((p) => (state.puzzleThemeFilter === "all" || p.theme === state.puzzleThemeFilter) && !solved.has(p.id));
      const fallback = state.roadmap.flatMap((tr) => tr.puzzles);
      const list = pool.length ? pool : fallback;
      if (list.length) openPuzzleById(list[Math.floor(Math.random() * list.length)].id);
    });

    $("timePresets").addEventListener("click", (e) => {
      const btn = e.target.closest(".preset");
      if (!btn) return;
      document.querySelectorAll(".preset").forEach((b) => b.classList.remove("active"));
      btn.classList.add("active");
      state.selectedTime = parseInt(btn.dataset.time, 10);
      state.selectedInc = parseInt(btn.dataset.inc, 10);
    });

    $("homeLink").addEventListener("click", showLobby);
    $("backToLobbyBtn").addEventListener("click", showLobby);
    $("refreshGamesBtn").addEventListener("click", loadPublicGames);
    $("quickMatchBtn").addEventListener("click", startQuickMatch);
    $("cancelMatchBtn").addEventListener("click", cancelMatchmaking);
    $("createInviteBtn").addEventListener("click", () => createNewGame(false));
    $("playBotBtn").addEventListener("click", () => createNewGame(true));

    $("joinCodeBtn").addEventListener("click", () => {
      const raw = $("joinCodeInput").value.trim();
      if (!raw) return;
      const parts = raw.split("/").filter(Boolean);
      const id = parts[parts.length - 1];
      openGame(id, false);
    });

    $("joinSeatBtn").addEventListener("click", joinCurrentGame);

    $("copyInviteBtn").addEventListener("click", () => {
      navigator.clipboard?.writeText($("inviteLinkInput").value);
      showToast(t("inviteCopied"));
    });

    $("flipBoardBtn").addEventListener("click", () => {
      state.flipped = !state.flipped;
      renderAll();
    });

    $("resignBtn").addEventListener("click", async () => {
      if (!confirm(t("confirmResign"))) return;
      try {
        const snap = await api(`/api/games/${state.gameId}/resign`, { method: "POST" });
        applySnapshot(snap, false);
      } catch (err) { showToast(err.message); }
    });

    const handleDraw = async () => {
      try {
        const snap = await api(`/api/games/${state.gameId}/draw`, { method: "POST" });
        applySnapshot(snap, false);
        showToast(snap.isFinished ? t("drawAgreed") : t("drawSent"));
      } catch (err) { showToast(err.message); }
    };
    $("offerDrawBtn").addEventListener("click", handleDraw);
    $("acceptDrawBtn").addEventListener("click", handleDraw);

    window.addEventListener("popstate", () => {
      const m = location.pathname.match(/^\/game\/([a-z0-9_-]+)/i);
      if (m) openGame(m[1]);
      else showLobby();
    });

    loadClusterStats();
    setInterval(loadClusterStats, 15000);

    const match = location.pathname.match(/^\/game\/([a-z0-9_-]+)/i);
    if (match) {
      openGame(match[1]);
    } else {
      loadPublicGames();
    }
  }

  init();
})();
