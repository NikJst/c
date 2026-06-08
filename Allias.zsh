git add .
git commit --amend --no-edit #'это обьединение коммитов с посленим. не забудь добавить в индекс git add .'
git commit --amend -m "Новое правильное название" 
git push --force    #'это принудительный пуш 

iconv -f WINDOWS-1251 -t UTF-8 "блейк.txt" > "блейк_utf8.txt" #'это форматировнаие под UTF-8 стандартная модель'

gh auth login

psql -U имя_пользователя -d имя_базы  => psql -U nj -d postgres

Сначала смотри PID:
lsof -i :3000
Потом убиваешь:
kill -9 <PID>

alias db='dotnet build'
alias dr='dotnet run'

function dbr() {
  dotnet build && dotnet run
}


# Путь к oh-my-zsh
export ZSH="$HOME/.oh-my-zsh"

# Ваша тема (можно оставить agnoster или другую)
ZSH_THEME="agnoster"

# Плагины, которые хотите использовать
plugins=(git)

# Подключаем oh-my-zsh
source $ZSH/oh-my-zsh.sh

dvideo <ссылка> | Ваш алиас: скачать mp3 через cookies Safari  | dvideo https://youtube.com/...