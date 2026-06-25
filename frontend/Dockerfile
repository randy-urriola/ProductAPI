# Imagen base para Node.js
FROM node:20-alpine AS base
WORKDIR /app

# Copiar dependencias
COPY package*.json ./
RUN npm install

# Copiar código
COPY . .

# Compilar Next.js en modo producción
RUN npm run build

# Imagen final para servir con Next.js
FROM node:20-alpine AS final
WORKDIR /app
COPY --from=base /app ./
EXPOSE 3000
CMD ["npm", "run", "start"]