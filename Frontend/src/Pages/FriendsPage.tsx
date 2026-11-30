
import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { API_URL } from '../config'

type FriendUser = {
  userId: number
  username: string
  friendshipId?: number | null
}

type FriendsPageProps = {
  onBack: () => void
  onNavigate: (path: string) => void
}

function FriendsPage({ onBack, onNavigate }: FriendsPageProps) {
  const [friends, setFriends] = useState<FriendUser[]>([])
  const [requests, setRequests] = useState<FriendUser[]>([])
  const [searchResults, setSearchResults] = useState<FriendUser[]>([])
  const [searchUsername, setSearchUsername] = useState('')
  const [loading, setLoading] = useState(true)
  const [searching, setSearching] = useState(false)
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')

  const getHeaders = () => {
    const token = localStorage.getItem('jwtToken')

    return {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`,
    }
  }

  const loadFriends = async () => {
    const [friendsResponse, requestsResponse] = await Promise.all([
      fetch(`${API_URL}/api/Friendship`, {
        headers: getHeaders(),
      }),
      fetch(`${API_URL}/api/Friendship/requests`, {
        headers: getHeaders(),
      }),
    ])

    if (!friendsResponse.ok || !requestsResponse.ok) {
      throw new Error('Could not load your friends. Please log in again.')
    }

    const friendsData = (await friendsResponse.json()) as FriendUser[]
    const requestsData = (await requestsResponse.json()) as FriendUser[]

    setFriends(friendsData)
    setRequests(requestsData)
  }

  useEffect(() => {
    const load = async () => {
      const token = localStorage.getItem('jwtToken')

      if (!token) {
        setError('You need to log in to use the friends feature.')
        setLoading(false)
        return
      }

      try {
        await loadFriends()
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Something went wrong.')
      } finally {
        setLoading(false)
      }
    }

    void load()
  }, [])

  const searchUsers = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    if (!searchUsername.trim()) return

    setSearching(true)
    setError('')
    setMessage('')
    setSearchResults([])

    try {
      const response = await fetch(
        `${API_URL}/api/Friendship/search?username=${encodeURIComponent(searchUsername.trim())}`,
        { headers: getHeaders() },
      )

      if (!response.ok) {
        throw new Error('Could not search for users.')
      }

      const data = (await response.json()) as FriendUser[]
      setSearchResults(data)

      if (data.length === 0) {
        setMessage('No users found.')
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Search failed.')
    } finally {
      setSearching(false)
    }
  }

  const sendRequest = async (userId: number) => {
    setError('')
    setMessage('')

    try {
      const response = await fetch(
        `${API_URL}/api/Friendship/request/${userId}`,
        {
          method: 'POST',
          headers: getHeaders(),
        },
      )

      if (!response.ok) {
        const responseMessage = await response.text()
        throw new Error(responseMessage || 'Could not send friend request.')
      }

      setMessage('Friend request sent!')
      setSearchResults((current) =>
        current.filter((user) => user.userId !== userId),
      )
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Could not send request.')
    }
  }

  const acceptRequest = async (friendshipId: number) => {
    setError('')
    setMessage('')

    try {
      const response = await fetch(
        `${API_URL}/api/Friendship/accept/${friendshipId}`,
        {
          method: 'PUT',
          headers: getHeaders(),
        },
      )

      if (!response.ok) {
        throw new Error('Could not accept friend request.')
      }

      await loadFriends()
      setMessage('Friend request accepted!')
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Something went wrong.')
    }
  }

  const removeFriend = async (friendshipId: number) => {
    const confirmed = window.confirm(
      'Are you sure you want to remove this friend?',
    )

    if (!confirmed) return

    setError('')
    setMessage('')

    try {
      const response = await fetch(
        `${API_URL}/api/Friendship/${friendshipId}`,
        {
          method: 'DELETE',
          headers: getHeaders(),
        },
      )

      if (!response.ok) {
        throw new Error('Could not remove friend.')
      }

      await loadFriends()
      setMessage('Friend removed.')
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Something went wrong.')
    }
  }

  return (
    <main className="friends-page">
      <button className="friends-back-button" type="button" onClick={onBack}>
        ← Back
      </button>

      <header className="friends-header">
        <p className="eyebrow">Play together</p>
        <h1>Friends</h1>
        <p>Find other players, manage your friend requests.</p>
      </header>

      {error && <p className="friends-message friends-error">{error}</p>}
      {message && <p className="friends-message friends-success">{message}</p>}

      {loading ? (
        <p className="friends-empty">Loading friends...</p>
      ) : (
        <div className="friends-layout">
          {/* LEFT COLUMN: Add friends and incoming requests */}
          <div className="friends-sidebar">
            <section className="friends-section">
              <div className="friends-section-heading">
                <div>
                  <p className="card-kicker">Find players</p>
                  <h2>Add a friend</h2>
                </div>
              </div>

              <form className="friends-search-form" onSubmit={searchUsers}>
                <input
                  type="text"
                  value={searchUsername}
                  onChange={(event) => setSearchUsername(event.target.value)}
                  placeholder="Search by username..."
                  aria-label="Search by username"
                />
                <button
                  type="submit"
                  disabled={searching || !searchUsername.trim()}
                >
                  {searching ? 'Searching...' : 'Search'}
                </button>
              </form>

              {searchResults.length > 0 && (
                <div className="friends-list">
                  {searchResults.map((user) => (
                    <div className="friend-row" key={user.userId}>
                      <div className="friend-avatar">
                        {user.username.charAt(0).toUpperCase()}
                      </div>
                      <div className="friend-info">
                        <strong>{user.username}</strong>
                        <span>Character Quiz player</span>
                      </div>
                      <button
                        className="friend-action-button"
                        type="button"
                        onClick={() => void sendRequest(user.userId)}
                      >
                        Add
                      </button>
                    </div>
                  ))}
                </div>
              )}
            </section>

            <section className="friends-section">
              <div className="friends-section-heading">
                <div>
                  <p className="card-kicker">Waiting for you</p>
                  <h2>Friend requests</h2>
                </div>
                <span className="friends-count">{requests.length}</span>
              </div>

              {requests.length === 0 ? (
                <p className="friends-empty">
                  You don't have any pending requests.
                </p>
              ) : (
                <div className="friends-list">
                  {requests.map((request) => (
                    <div className="friend-row" key={request.friendshipId}>
                      <div className="friend-avatar">
                        {request.username.charAt(0).toUpperCase()}
                      </div>
                      <div className="friend-info">
                        <strong>{request.username}</strong>
                        <span>Wants to be your friend</span>
                      </div>
                      <button
                        className="friend-action-button"
                        type="button"
                        disabled={!request.friendshipId}
                        onClick={() => void acceptRequest(request.friendshipId!)}
                      >
                        Accept
                      </button>
                    </div>
                  ))}
                </div>
              )}
            </section>
          </div>

          {/* RIGHT COLUMN: Your friends */}
          <section className="friends-section friends-main-section">
            <div className="friends-section-heading">
              <div>
                <p className="card-kicker">Your friends</p>
                <h2>My friends</h2>
              </div>
              <span className="friends-count">{friends.length}</span>
            </div>

            {friends.length === 0 ? (
              <p className="friends-empty">
                You haven't added any friends yet. Search for players on the
                left!
              </p>
            ) : (
              <div className="friends-list">
                {friends.map((friend) => (
                 <div className="friend-row" key={friend.friendshipId}>
                <button
                    className="friend-profile-button"
                    type="button"
                    onClick={() => onNavigate(`/profile/${friend.userId}`)}
                    title={`View ${friend.username}'s profile`}
                >
                    <div className="friend-avatar">
                    {friend.username.charAt(0).toUpperCase()}
                    </div>

                    <div className="friend-info">
                    <strong>{friend.username}</strong>
                    <span>View player profile →</span>
                    </div>
                </button>

                <button
                    className="friend-remove-button"
                    type="button"
                    disabled={!friend.friendshipId}
                    onClick={() => void removeFriend(friend.friendshipId!)}
                >
                    Remove
                </button>
                </div>
                ))}
              </div>
            )}
          </section>
        </div>
      )}
    </main>
  )
}

export default FriendsPage
