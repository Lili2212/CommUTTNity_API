FROM node:16

# Directorio de trabajo
WORKDIR /app

# Copiar el package.json y package-lock.json
COPY package.json package-lock.json ./

# Instalar las dependencias de npm
RUN npm install

# Instalar Cordova
RUN npm install -g cordova

# Copiar todo el código fuente
COPY . .

# Exponer el puerto 3000 (si tu aplicación lo usa)
EXPOSE 3000

# Comando para ejecutar la aplicación
CMD ["npm", "start"]
