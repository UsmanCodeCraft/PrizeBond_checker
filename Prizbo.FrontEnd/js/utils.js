/*

  CSS through JS
  Author: Awais Kazmi
  Date Created: July 11, 2019

  ********************************
  TABLE OF CONTENTS
  ********************************

  { className: value }

  #COLORS
  #BREAKPOINTS
  #GRID
  #FONTWEIGHTS
  #FONTSIZES
  #SPACING
  #SIZING
  #BORDERRADIUS
  #DISPLAY
  #FLEXBOX
  #DIRECTIONS
  #TEXTALIGNMENT
  #TEXTDECORATION
  #OVERFLOW
  #LINEHEIGHT
  #POSITION
  
*/

// #COLORS
let colors = {
  primary: '#18633e',
  black: "#000",
  green: '#18633e',
  white: "#fff",
  lgray: "#c9c9c9"
};

// #BREAKPOINTS
let breakpoints = {
  xs: 240,
  sm: 540,
  md: 768,
  lg: 992,
};

// #GRID
let grid = {
  columns: 12,
  gutter: 15
};

// #FONTWEIGHTS
let fontWeights = {
  normal: 400,
  bold: 600,
};

// #FONTSIZES
let fontSizes = {
  9: '9px',
  10: '10px',
  12: '12px',
  14: '14px',
  16: '16px',
  18: '18px',
  24: '24px',
  28: '28px',
  30: '30px',
  40: '40px'
};

// #SPACING
let spacing = {
  0: 0,
  4: 4,
  8: 8,
  10: 10,
  12: 12,
  15: 15,
  20: 20,
  30: 30,
  40: 40,
  50: 50,
  60: 60,
  65: 65,
  100: 100,
  150: 150
};

// #SIZING
let sizing = {
  0: 0,
  2: 2,
  4: 4,
  16: 16,
  20: 20,
  24: 24,
  30: 30,
  36: 36,
  48: 48,
  50: 50,
  54: 54,
  75: 75,
  100: 100
};

// #BORDERRADIUS
let borderRadius = {
  0: '0',
  1: '4px',
  2: '8px',
  3: '12px',
  full: '9999px'
};

// #DISPLAY
let display = {
  n: "none",
  b: "block",
  f: "flex",
  if: "inline-flex",
  i: "inline",
  ib: "inline-block"
};

// #FLEXBOX
let flexbox = {
  c: "center",
  fs: "flex-start",
  fe: "flex-end",
  sb: "space-between",
  sa: "space-around"
};

let flexDirections = {
  row: "row",
  column: "column"
};

// #DIRECTIONS
let directions = {
  all: "",
  top: "t",
  right: "r",
  bottom: "b",
  left: "l",
};

// #TEXTALIGNMENT
let textAlignment = {
  l: "left",
  c: "center",
  r: "right",
  j: "justify"
};

// #TEXTDECORATION
let textDecoration = {
  n: "none",
  o: "overline",
  t: "line-through",
  u: "underline"
};

// #OVERFLOW
let overflow = {
  h: "hidden",
  v: "visible",
  a: "auto"
};

// #LINEHEIGHT
let lineHeight = {
  1: 1,
  2: 1.2,
  3: 1.3,
  4: 1.4,
  5: 1.5,
  6: 1.6
};

// #POSITION
let position = {
  s: "static",
  r: "relative",
  a: "absolute",
  f: "fixed",
};

let css = {
  flexClasses: "",
  fontSizeClasses: "",
  gridClasses: "",
  marginClasses: "",
  paddingClasses: "",
  sizingClasses: "",
  borderRadius: ""
};

let cssClasses = [{
    css: "color",
    class: "text",
    rules: colors
  },
  {
    css: "background-color",
    class: "bg",
    rules: colors
  },
  {
    css: "display",
    class: "d",
    rules: display
  },
  {
    css: "font-weight",
    class: "fw",
    rules: fontWeights
  },
  {
    css: "text-align",
    class: "ta",
    rules: textAlignment
  },
  {
    css: "text-decoration",
    class: "td",
    rules: textDecoration
  },
  {
    css: "overflow",
    class: "ov",
    rules: overflow
  },
  {
    css: "justify-content",
    class: "jc",
    rules: flexbox
  },
  {
    css: "flex-direction",
    class: "fd",
    rules: flexDirections
  },
  {
    css: "position",
    class: "pos",
    rules: position
  },
  {
    css: 'font-size',
    class: 'fs',
    rules: fontSizes
  },
  {
    css: 'border-radius',
    class: 'r',
    rules: borderRadius
  },
  {
    css: 'line-height',
    class: 'lh',
    rules: lineHeight
  }
];

let finalClasses = "";

// *** GENERIC LOOP
for (rule of cssClasses) {
  for (var key in rule.rules) {
    finalClasses += `.${rule.class}-${key}{${rule.css}:${rule.rules[key]};}`;
  }
}

// *** GENERIC RESPONSIVE LOOP
for (b in breakpoints) {
  breakpoint = `@media(min-width:${breakpoints[b]}px){`;
  finalClasses += breakpoint;

  for (rule of cssClasses) {
    for (var key in rule.rules) {
      finalClasses += `.${rule.class}-${b}-${key}{${rule.css}:${
        rule.rules[key]
      };}`;
    }
  }

  finalClasses += "}";
}

// GRID
for (var b in breakpoints) {
  breakpoint = `@media(min-width:${breakpoints[b]}px){`;
  css.gridClasses += breakpoint;

  for (i = 1; i <= grid.columns; i++) {
    css.gridClasses += `.col-${b}-${i}{width:${(i / grid.columns) * 100}%;padding-left:${grid.gutter}px;padding-right:${grid.gutter}px;}`;
    css.gridClasses += `.col-${b}-offset-${i}{margin-left:${(i / grid.columns) * 100}%;}`;
    css.gridClasses += `.col-${b}-push-${i}{position:relative;left:${(i / grid.columns) * 100}%;}`;
    css.gridClasses += `.col-${b}-pull-${i}{position:relative;left:-${(i / grid.columns) * 100}%;}`;
  }

  css.gridClasses += "}";
}

// FLEXBOX: ALIGN
for (var key in flexbox) {
  if (key == "between" || key == "around") {
    continue;
  }
  css.flexClasses += `.align-${key}{align-items:${flexbox[key]};}`;
}

// FLEXBOX: RESPONSIVE
for (var b in breakpoints) {
  breakpoint = `@media(min-width:${breakpoints[b]}px){`;
  css.flexClasses += breakpoint;

  for (var key in flexbox) {
    if (key == "between" || key == "around") {
      continue;
    }
    css.flexClasses += `.align-${b}-${key}{align-items:${flexbox[key]};}`;
  }

  for (var key in flexbox) {
    css.flexClasses += `.justify-${b}-${key}{justify-content:${flexbox[key]};}`;
  }

  css.flexClasses += "}";
}

// SIZING
for (var s in sizing) {
  css.sizingClasses += `.h-${s}{height:${sizing[s]}px;}`;
  css.sizingClasses += `.h-${s}p{height:${sizing[s]}%;}`;
  css.sizingClasses += `.h-${s}vh{height:${sizing[s]}vh;}`;

  css.sizingClasses += `.w-${s}{width:${sizing[s]}px;}`;
  css.sizingClasses += `.w-${s}p{width:${sizing[s]}%;}`;
  css.sizingClasses += `.w-${s}vw{width:${sizing[s]}vw;}`;
}

// SIZING RESPONSIVE
for (var b in breakpoints) {
  for (var s in sizing) {
    breakpoint = `@media(min-width:${breakpoints[b]}px){`;
    css.sizingClasses += breakpoint;

    css.sizingClasses += `.h-${b}-${s}{height:${sizing[s]}px;}`;
    css.sizingClasses += `.h-${b}-${s}p{height:${sizing[s]}%;}`;
    css.sizingClasses += `.h-${b}-${s}vh{height:${sizing[s]}vh;}`;

    css.sizingClasses += `.w-${b}-${s}{width:${sizing[s]}px;}`;
    css.sizingClasses += `.w-${b}-${s}p{width:${sizing[s]}%;}`;
    css.sizingClasses += `.w-${b}-${s}vw{width:${sizing[s]}vw;}`;

    css.sizingClasses += "}";
  }
}

// MARGIN & PADDING
for (var s in spacing) {
  for (var dir in directions) {
    direction = dir == "all" ? "" : `-${dir}`;

    css.marginClasses += `.m${directions[dir]}-${s}{margin${direction}:${
      spacing[s]
    }px;}`;
    // AUTO MARGIN
    css.marginClasses += `.m${directions[dir]}-a{margin${direction}:auto;}`;
    css.paddingClasses += `.p${directions[dir]}-${s}{padding${direction}:${
      spacing[s]
    }px;}`;
  }
}

// MARGIN & PADDING: RESPONSIVE
for (var b in breakpoints) {
  breakpoint = `@media(min-width:${breakpoints[b]}px){`;
  css.marginClasses += breakpoint;
  css.paddingClasses += breakpoint;

  for (var s in spacing) {
    for (var dir in directions) {
      direction = dir == "all" ? "" : `-${dir}`;

      css.marginClasses += `.m${directions[dir]}-${b}-${s}{margin${direction}:${
        spacing[s]
      }px;}`;
      // AUTO MARGIN
      css.marginClasses += `.m${
        directions[dir]
      }-${b}-a{margin${direction}:auto;}`;
      css.paddingClasses += `.p${
        directions[dir]
      }-${b}-${s}{padding${direction}:${spacing[s]}px;}`;
    }
  }

  css.marginClasses += `}`;
  css.paddingClasses += `}`;
}

let style = document.createElement("style");

for (styles in css) {
  style.innerHTML += css[styles];
}

style.innerHTML += finalClasses;
styles += finalClasses;

document.getElementsByTagName("head")[0].appendChild(style);

// console.log(styles);