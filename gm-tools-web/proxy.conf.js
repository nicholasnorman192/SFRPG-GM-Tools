// Target the HTTPS endpoint directly: the API redirects http://localhost:5000 to https://localhost:5001
const target = "https://localhost:5001";

const PROXY_CONFIG = [
  {
    context: [
      "/api",
      "/openapi",
      "/scalar",
      "/weatherforecast",
      "/WeatherForecast"
    ],
    target: target,
    secure: false,
  }
];

module.exports = PROXY_CONFIG;
